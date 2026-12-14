namespace WowRallyingCryUtil
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = new System.ComponentModel.Container();
        private Button soundListenButton;
        private Label soundStatusLabel;
        private Label toneThresholdLabel;
        private NumericUpDown toneThresholdInput;
        private Label toneRatioLabel;
        private ProgressBar toneMatchBar;
        private Label processStatusLabel;
        private TableLayoutPanel layout;
        private Label descriptionLabel;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            layout = new TableLayoutPanel();
            descriptionLabel = new Label();
            soundListenButton = new Button();
            soundStatusLabel = new Label();
            toneThresholdLabel = new Label();
            toneThresholdInput = new NumericUpDown();
            toneRatioLabel = new Label();
            toneMatchBar = new ProgressBar();
            processStatusLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)toneThresholdInput).BeginInit();
            layout.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle());
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(descriptionLabel, 0, 0);
            layout.Controls.Add(soundListenButton, 0, 1);
            layout.Controls.Add(soundStatusLabel, 1, 1);
            layout.Controls.Add(toneThresholdLabel, 0, 2);
            layout.Controls.Add(toneThresholdInput, 1, 2);
            layout.Controls.Add(toneRatioLabel, 0, 3);
            layout.Controls.Add(toneMatchBar, 0, 4);
            layout.SetColumnSpan(toneMatchBar, 2);
            layout.Controls.Add(processStatusLabel, 0, 5);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(16);
            layout.RowCount = 6;
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle());
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Size = new Size(650, 270);
            layout.TabIndex = 0;
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            layout.SetColumnSpan(descriptionLabel, 2);
            descriptionLabel.Location = new Point(19, 19);
            descriptionLabel.Margin = new Padding(3, 3, 3, 16);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new Size(607, 30);
            descriptionLabel.TabIndex = 0;
            descriptionLabel.Text = resources.GetString("descriptionLabel.Text");
            // 
            // soundListenButton
            // 
            soundListenButton.AutoSize = true;
            soundListenButton.Location = new Point(19, 65);
            soundListenButton.Name = "soundListenButton";
            soundListenButton.Size = new Size(137, 25);
            soundListenButton.TabIndex = 6;
            soundListenButton.Text = "Enable WoW closing";
            soundListenButton.Click += SoundListenButton_Click;
            // 
            // soundStatusLabel
            // 
            soundStatusLabel.Anchor = AnchorStyles.Left;
            soundStatusLabel.AutoSize = true;
            soundStatusLabel.Location = new Point(169, 70);
            soundStatusLabel.Margin = new Padding(10, 3, 3, 3);
            soundStatusLabel.Name = "soundStatusLabel";
            soundStatusLabel.Size = new Size(131, 15);
            soundStatusLabel.TabIndex = 7;
            soundStatusLabel.Text = "Starting audio monitor...";
            // 
            // toneThresholdLabel
            // 
            toneThresholdLabel.Anchor = AnchorStyles.Left;
            toneThresholdLabel.AutoSize = true;
            toneThresholdLabel.Location = new Point(19, 103);
            toneThresholdLabel.Name = "toneThresholdLabel";
            toneThresholdLabel.Size = new Size(128, 15);
            toneThresholdLabel.TabIndex = 8;
            toneThresholdLabel.Text = "Tone energy threshold:";
            // 
            // toneThresholdInput
            // 
            toneThresholdInput.DecimalPlaces = 3;
            toneThresholdInput.Increment = 0.001M;
            toneThresholdInput.Location = new Point(169, 100);
            toneThresholdInput.Maximum = 1.000M;
            toneThresholdInput.Minimum = 0.001M;
            toneThresholdInput.Name = "toneThresholdInput";
            toneThresholdInput.Size = new Size(100, 23);
            toneThresholdInput.TabIndex = 8;
            toneThresholdInput.Value = 0.100M;
            // 
            // toneRatioLabel
            // 
            toneRatioLabel.AutoSize = true;
            layout.SetColumnSpan(toneRatioLabel, 2);
            toneRatioLabel.Location = new Point(19, 137);
            toneRatioLabel.Margin = new Padding(3, 8, 3, 3);
            toneRatioLabel.Name = "toneRatioLabel";
            toneRatioLabel.Size = new Size(214, 15);
            toneRatioLabel.TabIndex = 9;
            toneRatioLabel.Text = "Live best tone energy ratio: — (threshold: 0.100; bar fills at threshold)";
            // 
            // toneMatchBar
            // 
            toneMatchBar.Location = new Point(19, 158);
            toneMatchBar.Margin = new Padding(3, 3, 3, 3);
            toneMatchBar.Name = "toneMatchBar";
            toneMatchBar.Size = new Size(607, 20);
            toneMatchBar.Style = ProgressBarStyle.Continuous;
            toneMatchBar.TabIndex = 10;
            // 
            // processStatusLabel
            // 
            processStatusLabel.AutoSize = true;
            layout.SetColumnSpan(processStatusLabel, 2);
            processStatusLabel.Location = new Point(19, 193);
            processStatusLabel.Margin = new Padding(3, 8, 3, 3);
            processStatusLabel.Name = "processStatusLabel";
            processStatusLabel.Size = new Size(116, 15);
            processStatusLabel.TabIndex = 11;
            processStatusLabel.Text = "Checking for WoW...";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(650, 270);
            Controls.Add(layout);
            MinimumSize = new Size(580, 305);
            Name = "MainForm";
            Text = "WoW Rallying Cry Util";
            ((System.ComponentModel.ISupportInitialize)toneThresholdInput).EndInit();
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

    }
}
