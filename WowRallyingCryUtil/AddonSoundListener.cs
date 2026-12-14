using System.ComponentModel;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace WowRallyingCryUtil;

/// <summary>
/// Captures system playback audio and detects the addon's repeated signal tone sequence.
/// </summary>
internal sealed class AddonSoundListener : Component
{
    private static readonly int[] SignalFrequencies = [620, 880, 1130, 1470, 1810, 2270, 620, 880, 1130, 1470, 1810, 2270];
    private readonly object _sequenceLock = new();
    private readonly List<float> _sampleBuffer = [];
    private double _minimumToneEnergyRatio = 0.1;
    private double _lastToneEnergyRatio;
    private WasapiLoopbackCapture? _capture;
    private int _sampleRate;
    private int _windowSize;
    private int _stepSize;
    private int _nextToneIndex;
    private int _lastCandidate = -1;
    private int _isArmed;

    /// <summary>Raised after the complete addon signal tone sequence is detected while armed.</summary>
    public event EventHandler? SignalDetected;

    /// <summary>Raised when audio capture stops because of an error.</summary>
    public event Action<Exception>? CaptureFailed;

    /// <summary>Gets whether system playback audio is currently being monitored.</summary>
    public bool IsMonitoring => _capture is not null;

    /// <summary>Gets or sets whether detecting the complete signal sequence raises <see cref="SignalDetected"/>.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool IsArmed
    {
        get => Volatile.Read(ref _isArmed) != 0;
        set
        {
            lock (_sequenceLock)
            {
                Volatile.Write(ref _isArmed, value ? 1 : 0);
                _nextToneIndex = 0;
                _lastCandidate = -1;
            }
        }
    }

    /// <summary>Gets the strongest measured signal-tone energy ratio from the latest audio window.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double LastToneEnergyRatio => Volatile.Read(ref _lastToneEnergyRatio);

    /// <summary>Gets or sets the minimum tone energy ratio accepted as a signal tone.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is not finite or is outside the range (0, 1].</exception>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double MinimumToneEnergyRatio
    {
        get => Volatile.Read(ref _minimumToneEnergyRatio);
        set
        {
            if (!double.IsFinite(value) || value <= 0 || value > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "The tone energy threshold must be greater than 0 and no greater than 1.");
            }

            Volatile.Write(ref _minimumToneEnergyRatio, value);
        }
    }

    /// <summary>Starts monitoring the Windows default playback device.</summary>
    /// <exception cref="NotSupportedException">The playback device uses an unsupported audio format.</exception>
    public void Start()
    {
        if (_capture is not null)
        {
            return;
        }

        var capture = new WasapiLoopbackCapture();
        if (capture.WaveFormat.Encoding is not (WaveFormatEncoding.IeeeFloat or WaveFormatEncoding.Pcm))
        {
            capture.Dispose();
            throw new NotSupportedException($"Unsupported Windows audio format: {capture.WaveFormat.Encoding}.");
        }

        if (capture.WaveFormat.Encoding == WaveFormatEncoding.Pcm
            && capture.WaveFormat.BitsPerSample is not (8 or 16 or 24 or 32))
        {
            capture.Dispose();
            throw new NotSupportedException($"Unsupported PCM bit depth: {capture.WaveFormat.BitsPerSample}.");
        }

        _sampleRate = capture.WaveFormat.SampleRate;
        _windowSize = Math.Max(1, _sampleRate / 10);
        _stepSize = Math.Max(1, _sampleRate / 20);
        _sampleBuffer.Clear();
        _nextToneIndex = 0;
        _lastCandidate = -1;
        Volatile.Write(ref _lastToneEnergyRatio, 0);
        capture.DataAvailable += Capture_DataAvailable;
        capture.RecordingStopped += Capture_RecordingStopped;
        _capture = capture;
        try
        {
            capture.StartRecording();
        }
        catch
        {
            _capture = null;
            capture.DataAvailable -= Capture_DataAvailable;
            capture.RecordingStopped -= Capture_RecordingStopped;
            capture.Dispose();
            throw;
        }
    }

    /// <summary>Stops monitoring and disarms signal detection.</summary>
    public void Stop()
    {
        var capture = _capture;
        _capture = null;
        if (capture is null)
        {
            return;
        }

        IsArmed = false;
        Volatile.Write(ref _lastToneEnergyRatio, 0);
        capture.DataAvailable -= Capture_DataAvailable;
        capture.RecordingStopped -= Capture_RecordingStopped;
        if (capture.CaptureState == CaptureState.Capturing)
        {
            capture.StopRecording();
        }

        capture.Dispose();
        _sampleBuffer.Clear();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Stop();
        }

        base.Dispose(disposing);
    }

    private void Capture_DataAvailable(object? sender, WaveInEventArgs e)
    {
        var capture = _capture;
        if (capture is null)
        {
            return;
        }

        var format = capture.WaveFormat;
        var bytesPerSample = format.BitsPerSample / 8;
        var bytesPerFrame = bytesPerSample * format.Channels;
        if (bytesPerFrame == 0)
        {
            return;
        }

        var frames = e.BytesRecorded / bytesPerFrame;
        for (var frame = 0; frame < frames; frame++)
        {
            var frameOffset = frame * bytesPerFrame;
            var monoSample = 0f;
            for (var channel = 0; channel < format.Channels; channel++)
            {
                monoSample += ReadSample(e.Buffer, frameOffset + channel * bytesPerSample, format);
            }

            _sampleBuffer.Add(monoSample / format.Channels);
        }

        while (_sampleBuffer.Count >= _windowSize)
        {
            var candidate = FindToneCandidate(_sampleBuffer, _windowSize, _sampleRate, out var toneEnergyRatio);
            Volatile.Write(ref _lastToneEnergyRatio, toneEnergyRatio);
            ProcessCandidate(candidate);
            _sampleBuffer.RemoveRange(0, Math.Min(_stepSize, _sampleBuffer.Count));
        }
    }

    private static float ReadSample(byte[] data, int offset, WaveFormat format)
    {
        if (format.Encoding == WaveFormatEncoding.IeeeFloat)
        {
            return BitConverter.ToSingle(data, offset);
        }

        return format.BitsPerSample switch
        {
            8 => (data[offset] - 128) / 128f,
            16 => BitConverter.ToInt16(data, offset) / 32768f,
            24 => Read24BitSample(data, offset),
            32 => BitConverter.ToInt32(data, offset) / 2147483648f,
            _ => 0f,
        };
    }

    private static float Read24BitSample(byte[] data, int offset)
    {
        var value = data[offset] | (data[offset + 1] << 8) | (data[offset + 2] << 16);
        if ((value & 0x800000) != 0)
        {
            value |= unchecked((int)0xFF000000);
        }

        return value / 8388608f;
    }

    private int FindToneCandidate(List<float> samples, int sampleCount, int sampleRate, out double bestRatio)
    {
        bestRatio = 0;
        double meanSquare = 0;
        for (var i = 0; i < sampleCount; i++)
        {
            meanSquare += samples[i] * samples[i];
        }

        meanSquare /= sampleCount;
        if (meanSquare < 0.000001)
        {
            return -1;
        }

        var bestIndex = -1;
        for (var i = 0; i < SignalFrequencies.Length / 2; i++)
        {
            var ratio = GoertzelPower(samples, sampleCount, SignalFrequencies[i], sampleRate)
                / (sampleCount * (double)sampleCount * meanSquare);
            if (ratio > bestRatio)
            {
                bestRatio = ratio;
                bestIndex = i;
            }
        }

        return bestRatio >= MinimumToneEnergyRatio ? bestIndex : -1;
    }

    private static double GoertzelPower(List<float> samples, int sampleCount, int frequency, int sampleRate)
    {
        var omega = 2 * Math.PI * frequency / sampleRate;
        var coefficient = 2 * Math.Cos(omega);
        double previous = 0;
        double previousPrevious = 0;
        for (var i = 0; i < sampleCount; i++)
        {
            var current = samples[i] + coefficient * previous - previousPrevious;
            previousPrevious = previous;
            previous = current;
        }

        return previousPrevious * previousPrevious + previous * previous - coefficient * previous * previousPrevious;
    }

    private void ProcessCandidate(int candidate)
    {
        lock (_sequenceLock)
        {
            if (candidate == _lastCandidate)
            {
                return;
            }

            _lastCandidate = candidate;
            if (candidate < 0)
            {
                return;
            }

            var expected = _nextToneIndex % (SignalFrequencies.Length / 2);
            if (candidate == expected)
            {
                _nextToneIndex++;
                if (_nextToneIndex == SignalFrequencies.Length)
                {
                    _nextToneIndex = 0;
                    if (IsArmed)
                    {
                        SignalDetected?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            else if (candidate == 0)
            {
                _nextToneIndex = 1;
            }
            else
            {
                _nextToneIndex = 0;
            }
        }
    }

    private void Capture_RecordingStopped(object? sender, StoppedEventArgs e)
    {
        if (e.Exception is not null)
        {
            CaptureFailed?.Invoke(e.Exception);
        }
    }

}
