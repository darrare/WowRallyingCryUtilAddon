using System.Diagnostics;

namespace WowRallyingCryUtil
{
    /// <summary>
    /// Monitors the WoW addon signal and optionally closes the detected WoW client.
    /// </summary>
    public partial class MainForm : Form
    {
        private static readonly string[] WowProcessNames = ["Wow", "Wow-64", "WowClassic", "WowClassicT"];

        private readonly System.Windows.Forms.Timer _processTimer = new() { Interval = 1000 };
        private readonly System.Windows.Forms.Timer _diagnosticTimer = new() { Interval = 150 };
        private readonly AddonSoundListener _soundListener = new();
        private bool _handlingSoundSignal;

        /// <summary>Initializes the user interface and starts audio and WoW process monitoring.</summary>
        public MainForm()
        {
            InitializeComponent();
            components.Add(_processTimer);
            components.Add(_diagnosticTimer);
            components.Add(_soundListener);
            _soundListener.MinimumToneEnergyRatio = (double)toneThresholdInput.Value;
            toneThresholdInput.ValueChanged += ToneThresholdInput_ValueChanged;
            _diagnosticTimer.Tick += UpdateToneDiagnostics;
            _diagnosticTimer.Start();
            _soundListener.SignalDetected += SoundListener_SignalDetected;
            _soundListener.CaptureFailed += SoundListener_CaptureFailed;
            _processTimer.Tick += UpdateProcessStatus;
            _processTimer.Start();
            UpdateProcessStatus(this, EventArgs.Empty);
            StartAudioMonitoring();
        }

        private void ToneThresholdInput_ValueChanged(object? sender, EventArgs e)
        {
            _soundListener.MinimumToneEnergyRatio = (double)toneThresholdInput.Value;
            UpdateToneDiagnostics(this, EventArgs.Empty);
        }

        private void UpdateToneDiagnostics(object? sender, EventArgs e)
        {
            var ratio = _soundListener.LastToneEnergyRatio;
            var threshold = _soundListener.MinimumToneEnergyRatio;
            toneRatioLabel.Text = _soundListener.IsMonitoring
                ? $"Live best tone energy ratio: {ratio:F4} (threshold: {threshold:F3}; bar fills at threshold)"
                : $"Live best tone energy ratio: — (threshold: {threshold:F3}; bar fills at threshold)";
            toneMatchBar.Value = Math.Clamp((int)Math.Round(ratio / threshold * toneMatchBar.Maximum), toneMatchBar.Minimum, toneMatchBar.Maximum);
        }

        private void StartAudioMonitoring()
        {
            try
            {
                _soundListener.Start();
                soundStatusLabel.Text = "Audio is monitored continuously; WoW closing is disabled.";
                soundStatusLabel.ForeColor = SystemColors.ControlText;
                soundListenButton.Text = "Enable WoW closing";
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {
                soundStatusLabel.Text = $"Could not start audio monitoring: {ex.Message}";
                soundStatusLabel.ForeColor = Color.DarkRed;
            }
            catch (InvalidOperationException ex)
            {
                soundStatusLabel.Text = $"Could not start audio monitoring: {ex.Message}";
                soundStatusLabel.ForeColor = Color.DarkRed;
            }
            catch (NotSupportedException ex)
            {
                soundStatusLabel.Text = $"Could not start audio monitoring: {ex.Message}";
                soundStatusLabel.ForeColor = Color.DarkRed;
            }
        }

        private void SoundListenButton_Click(object? sender, EventArgs e)
        {
            if (_soundListener.IsArmed)
            {
                _soundListener.IsArmed = false;
                soundListenButton.Text = "Enable WoW closing";
                soundStatusLabel.Text = "Audio is monitored continuously; WoW closing is disabled.";
                soundStatusLabel.ForeColor = SystemColors.ControlText;
            }
            else
            {
                if (!_soundListener.IsMonitoring)
                {
                    StartAudioMonitoring();
                    if (!_soundListener.IsMonitoring)
                    {
                        return;
                    }
                }

                _soundListener.IsArmed = true;
                soundListenButton.Text = "Disable WoW closing";
                soundStatusLabel.Text = "Audio is monitored continuously; WoW will close when the addon signal plays.";
                soundStatusLabel.ForeColor = Color.DarkGreen;
            }

            UpdateProcessStatus(this, EventArgs.Empty);
        }

        private void SoundListener_SignalDetected(object? sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            BeginInvoke(new Action(() => _ = HandleSoundSignalAsync()));
        }

        private void SoundListener_CaptureFailed(Exception exception)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                _soundListener.Stop();
                soundStatusLabel.Text = $"Audio monitoring stopped: {exception.Message}";
                soundStatusLabel.ForeColor = Color.DarkRed;
                soundListenButton.Text = "Enable WoW closing";
                UpdateToneDiagnostics(this, EventArgs.Empty);
                UpdateProcessStatus(this, EventArgs.Empty);
            }));
        }

        private async Task HandleSoundSignalAsync()
        {
            if (_handlingSoundSignal)
            {
                return;
            }

            _handlingSoundSignal = true;
            _soundListener.IsArmed = false;
            soundListenButton.Text = "Enable WoW closing";
            soundListenButton.Enabled = false;
            soundStatusLabel.Text = "Addon signal detected; closing WoW...";
            soundStatusLabel.ForeColor = Color.DarkGreen;

            try
            {
                UpdateProcessStatus(this, EventArgs.Empty);
                soundStatusLabel.Text = await Task.Run(CloseWowProcesses);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                soundStatusLabel.Text = $"Unable to close WoW: {ex.Message}";
            }
            catch (UnauthorizedAccessException ex)
            {
                soundStatusLabel.Text = $"Unable to close WoW: {ex.Message}";
            }
            catch (System.Runtime.InteropServices.COMException ex)
            {
                soundStatusLabel.Text = $"Unable to stop audio capture: {ex.Message}";
            }
            finally
            {
                soundListenButton.Text = "Enable WoW closing";
                soundListenButton.Enabled = true;
                _handlingSoundSignal = false;
                UpdateProcessStatus(this, EventArgs.Empty);
            }
        }

        private void UpdateProcessStatus(object? sender, EventArgs e)
        {
            try
            {
                var processes = WowProcessNames.SelectMany(Process.GetProcessesByName).ToArray();
                var wowIsRunning = processes.Length > 0;
                foreach (var process in processes)
                {
                    process.Dispose();
                }

                processStatusLabel.Text = wowIsRunning
                    ? (_soundListener.IsArmed ? "WoW detected — ready to close when the addon signal plays." : "WoW client detected; automatic closing is disabled.")
                    : "WoW client not detected.";
                processStatusLabel.ForeColor = wowIsRunning ? Color.DarkGreen : SystemColors.ControlText;
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                processStatusLabel.Text = $"Unable to check WoW process: {ex.Message}";
                processStatusLabel.ForeColor = Color.DarkRed;
            }
        }

        private static string CloseWowProcesses()
        {
            var processes = WowProcessNames.SelectMany(Process.GetProcessesByName).DistinctBy(process => process.Id).ToArray();
            if (processes.Length == 0)
            {
                return "Addon signal detected, but no WoW client process was found.";
            }

            foreach (var process in processes)
            {
                try
                {
                    process.CloseMainWindow();
                }
                catch (InvalidOperationException ex)
                {
                    process.Dispose();
                    return $"Unable to inspect WoW process: {ex.Message}";
                }
            }

            foreach (var process in processes)
            {
                try
                {
                    if (!process.WaitForExit(5000))
                    {
                        process.Kill(entireProcessTree: true);
                        if (!process.WaitForExit(5000))
                        {
                            process.Dispose();
                            return "WoW did not exit after the close request.";
                        }
                    }
                }
                catch (InvalidOperationException ex)
                {
                    process.Dispose();
                    return $"Unable to close WoW: {ex.Message}";
                }
                catch (System.ComponentModel.Win32Exception ex)
                {
                    process.Dispose();
                    return $"Unable to close WoW: {ex.Message}";
                }
                catch (UnauthorizedAccessException ex)
                {
                    process.Dispose();
                    return $"Unable to close WoW: {ex.Message}";
                }
                finally
                {
                    process.Dispose();
                }
            }

            return "Addon signal detected; WoW closed.";
        }
    }
}
