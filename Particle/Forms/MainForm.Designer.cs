namespace Particle.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Text = "Particle Monitor Client V1.0";
            this.ClientSize = new System.Drawing.Size(1059, 732);
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);

            // Frame 1 - Monitor
            groupBoxMonitor = new System.Windows.Forms.GroupBox();
            groupBoxMonitor.Text = "ZN-PD Particle Monitor";
            groupBoxMonitor.Location = new System.Drawing.Point(12, 12);
            groupBoxMonitor.Size = new System.Drawing.Size(1035, 293);
            groupBoxMonitor.TabIndex = 0;
            this.Controls.Add(groupBoxMonitor);

            // IP Label & TextBox
            lblIP = new System.Windows.Forms.Label();
            lblIP.Text = "IP to connect to";
            lblIP.Location = new System.Drawing.Point(15, 25);
            lblIP.AutoSize = true;
            groupBoxMonitor.Controls.Add(lblIP);

            txtClientIP = new System.Windows.Forms.TextBox();
            txtClientIP.Text = "192.168.1.99";
            txtClientIP.Location = new System.Drawing.Point(147, 25);
            txtClientIP.Size = new System.Drawing.Size(194, 23);
            groupBoxMonitor.Controls.Add(txtClientIP);

            // Port Label & TextBox
            lblPort = new System.Windows.Forms.Label();
            lblPort.Text = "Connect to Port";
            lblPort.Location = new System.Drawing.Point(15, 62);
            lblPort.AutoSize = true;
            groupBoxMonitor.Controls.Add(lblPort);

            txtClientPort = new System.Windows.Forms.TextBox();
            txtClientPort.Text = "2323";
            txtClientPort.Location = new System.Drawing.Point(147, 62);
            txtClientPort.Size = new System.Drawing.Size(194, 23);
            groupBoxMonitor.Controls.Add(txtClientPort);

            // Status Label
            lblStatus = new System.Windows.Forms.Label();
            lblStatus.Text = "Status";
            lblStatus.Location = new System.Drawing.Point(15, 98);
            lblStatus.AutoSize = true;
            groupBoxMonitor.Controls.Add(lblStatus);

            lblClientStatus = new System.Windows.Forms.Label();
            lblClientStatus.Text = "Not Connected";
            lblClientStatus.Location = new System.Drawing.Point(147, 98);
            lblClientStatus.AutoSize = true;
            groupBoxMonitor.Controls.Add(lblClientStatus);

            // Stocker Name Label & ComboBox
            groupBoxStocker = new System.Windows.Forms.GroupBox();
            groupBoxStocker.Text = "Stocker Name";
            groupBoxStocker.Location = new System.Drawing.Point(288, 180);
            groupBoxStocker.Size = new System.Drawing.Size(158, 98);
            groupBoxMonitor.Controls.Add(groupBoxStocker);

            comboStockerName = new System.Windows.Forms.ComboBox();
            comboStockerName.Location = new System.Drawing.Point(15, 36);
            comboStockerName.Size = new System.Drawing.Size(110, 23);
            comboStockerName.SelectedIndexChanged += new System.EventHandler(this.ComboStockerName_SelectedIndexChanged);
            groupBoxStocker.Controls.Add(comboStockerName);

            // Connect Button
            btnConnect = new System.Windows.Forms.Button();
            btnConnect.Text = "Connect";
            btnConnect.Location = new System.Drawing.Point(147, 240);
            btnConnect.Size = new System.Drawing.Size(122, 38);
            btnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            groupBoxMonitor.Controls.Add(btnConnect);

            // Send Button
            btnSend = new System.Windows.Forms.Button();
            btnSend.Text = "Send";
            btnSend.Location = new System.Drawing.Point(15, 240);
            btnSend.Size = new System.Drawing.Size(122, 38);
            btnSend.Enabled = false;
            btnSend.Click += new System.EventHandler(this.BtnSend_Click);
            groupBoxMonitor.Controls.Add(btnSend);

            // Disconnect Button
            btnDisconnect = new System.Windows.Forms.Button();
            btnDisconnect.Text = "Connect Close";
            btnDisconnect.Location = new System.Drawing.Point(144, 240);
            btnDisconnect.Size = new System.Drawing.Size(122, 38);
            btnDisconnect.Enabled = false;
            btnDisconnect.Click += new System.EventHandler(this.BtnDisconnect_Click);
            groupBoxMonitor.Controls.Add(btnDisconnect);

            // Timer Toggle Button
            btnTimerToggle = new System.Windows.Forms.Button();
            btnTimerToggle.Text = "Timer Disable";
            btnTimerToggle.Location = new System.Drawing.Point(12, 240);
            btnTimerToggle.Size = new System.Drawing.Size(122, 38);
            btnTimerToggle.Enabled = false;
            btnTimerToggle.Click += new System.EventHandler(this.BtnTimerToggle_Click);
            groupBoxMonitor.Controls.Add(btnTimerToggle);

            // Message TextBox
            txtMessage = new System.Windows.Forms.TextBox();
            txtMessage.Location = new System.Drawing.Point(12, 132);
            txtMessage.Size = new System.Drawing.Size(997, 97);
            txtMessage.Multiline = true;
            txtMessage.ReadOnly = true;
            groupBoxMonitor.Controls.Add(txtMessage);

            // Timer Interval Label & TextBox
            lblTimerSet = new System.Windows.Forms.Label();
            lblTimerSet.Text = "Timer Set (ms):";
            lblTimerSet.Location = new System.Drawing.Point(372, 48);
            lblTimerSet.AutoSize = true;
            groupBoxMonitor.Controls.Add(lblTimerSet);

            txtTimerInterval = new System.Windows.Forms.TextBox();
            txtTimerInterval.Text = "60000";
            txtTimerInterval.Location = new System.Drawing.Point(492, 48);
            txtTimerInterval.Size = new System.Drawing.Size(86, 23);
            groupBoxMonitor.Controls.Add(txtTimerInterval);

            // Particle Spec Labels & TextBoxes
            lblParticleSpec = new System.Windows.Forms.Label();
            lblParticleSpec.Text = "Particle SPEC:";
            lblParticleSpec.Location = new System.Drawing.Point(624, 24);
            lblParticleSpec.AutoSize = true;
            groupBoxMonitor.Controls.Add(lblParticleSpec);

            // 0.3um Spec
            lbl03um = new System.Windows.Forms.Label();
            lbl03um.Text = "0.3 um";
            lbl03um.Location = new System.Drawing.Point(744, 24);
            lbl03um.AutoSize = true;
            groupBoxMonitor.Controls.Add(lbl03um);

            txt03Spec = new System.Windows.Forms.TextBox();
            txt03Spec.Text = "30";
            txt03Spec.Location = new System.Drawing.Point(804, 24);
            txt03Spec.Size = new System.Drawing.Size(86, 23);
            groupBoxMonitor.Controls.Add(txt03Spec);

            // 0.5um Spec
            lbl05um = new System.Windows.Forms.Label();
            lbl05um.Text = "0.5 um";
            lbl05um.Location = new System.Drawing.Point(744, 48);
            lbl05um.AutoSize = true;
            groupBoxMonitor.Controls.Add(lbl05um);

            txt05Spec = new System.Windows.Forms.TextBox();
            txt05Spec.Text = "10";
            txt05Spec.Location = new System.Drawing.Point(804, 48);
            txt05Spec.Size = new System.Drawing.Size(86, 23);
            groupBoxMonitor.Controls.Add(txt05Spec);

            // 1.0um Spec
            lbl10um = new System.Windows.Forms.Label();
            lbl10um.Text = "1.0 um";
            lbl10um.Location = new System.Drawing.Point(744, 72);
            lbl10um.AutoSize = true;
            groupBoxMonitor.Controls.Add(lbl10um);

            txt10Spec = new System.Windows.Forms.TextBox();
            txt10Spec.Text = "1";
            txt10Spec.Location = new System.Drawing.Point(804, 72);
            txt10Spec.Size = new System.Drawing.Size(86, 23);
            groupBoxMonitor.Controls.Add(txt10Spec);

            // Particle Values
            lbl03umVal = new System.Windows.Forms.Label();
            lbl03umVal.Text = "0.3 um";
            lbl03umVal.Location = new System.Drawing.Point(825, 180);
            lbl03umVal.AutoSize = true;
            groupBoxMonitor.Controls.Add(lbl03umVal);

            txt03Value = new System.Windows.Forms.TextBox();
            txt03Value.Text = "0";
            txt03Value.Location = new System.Drawing.Point(888, 180);
            txt03Value.Size = new System.Drawing.Size(86, 23);
            txt03Value.ReadOnly = true;
            groupBoxMonitor.Controls.Add(txt03Value);

            lbl05umVal = new System.Windows.Forms.Label();
            lbl05umVal.Text = "0.5 um";
            lbl05umVal.Location = new System.Drawing.Point(825, 216);
            lbl05umVal.AutoSize = true;
            groupBoxMonitor.Controls.Add(lbl05umVal);

            txt05Value = new System.Windows.Forms.TextBox();
            txt05Value.Text = "0";
            txt05Value.Location = new System.Drawing.Point(888, 216);
            txt05Value.Size = new System.Drawing.Size(86, 23);
            txt05Value.ReadOnly = true;
            groupBoxMonitor.Controls.Add(txt05Value);

            lbl10umVal = new System.Windows.Forms.Label();
            lbl10umVal.Text = "1.0 um";
            lbl10umVal.Location = new System.Drawing.Point(825, 252);
            lbl10umVal.AutoSize = true;
            groupBoxMonitor.Controls.Add(lbl10umVal);

            txt10Value = new System.Windows.Forms.TextBox();
            txt10Value.Text = "0";
            txt10Value.Location = new System.Drawing.Point(888, 252);
            txt10Value.Size = new System.Drawing.Size(86, 23);
            txt10Value.ReadOnly = true;
            groupBoxMonitor.Controls.Add(txt10Value);

            // Indicator Panels
            indicator03 = new System.Windows.Forms.Panel();
            indicator03.BackColor = System.Drawing.Color.Green;
            indicator03.Location = new System.Drawing.Point(984, 180);
            indicator03.Size = new System.Drawing.Size(25, 25);
            groupBoxMonitor.Controls.Add(indicator03);

            indicator05 = new System.Windows.Forms.Panel();
            indicator05.BackColor = System.Drawing.Color.Green;
            indicator05.Location = new System.Drawing.Point(984, 216);
            indicator05.Size = new System.Drawing.Size(25, 25);
            groupBoxMonitor.Controls.Add(indicator05);

            indicator10 = new System.Windows.Forms.Panel();
            indicator10.BackColor = System.Drawing.Color.Green;
            indicator10.Location = new System.Drawing.Point(984, 252);
            indicator10.Size = new System.Drawing.Size(25, 25);
            groupBoxMonitor.Controls.Add(indicator10);

            // Frame 2 - Chart
            groupBoxChart = new System.Windows.Forms.GroupBox();
            groupBoxChart.Text = "Monitor Chart";
            groupBoxChart.Location = new System.Drawing.Point(12, 312);
            groupBoxChart.Size = new System.Drawing.Size(1035, 408);
            groupBoxChart.TabIndex = 1;
            this.Controls.Add(groupBoxChart);

            pictureBoxChart = new System.Windows.Forms.PictureBox();
            pictureBoxChart.BackColor = System.Drawing.Color.White;
            pictureBoxChart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pictureBoxChart.Location = new System.Drawing.Point(12, 24);
            pictureBoxChart.Size = new System.Drawing.Size(1009, 376);
            pictureBoxChart.TabIndex = 0;
            groupBoxChart.Controls.Add(pictureBoxChart);

            // Timers
            timer1 = new System.Windows.Forms.Timer(this.components);
            timer1.Interval = 5000;
            timer1.Tick += new System.EventHandler(this.Timer1_Tick);

            timer2 = new System.Windows.Forms.Timer(this.components);
            timer2.Interval = 5000;
            timer2.Tick += new System.EventHandler(this.Timer2_Tick);

            timer3 = new System.Windows.Forms.Timer(this.components);
            timer3.Tick += new System.EventHandler(this.Timer3_Tick);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Control declarations
        private System.Windows.Forms.GroupBox groupBoxMonitor;
        private System.Windows.Forms.GroupBox groupBoxChart;
        private System.Windows.Forms.GroupBox groupBoxStocker;
        private System.Windows.Forms.TextBox txtClientIP;
        private System.Windows.Forms.TextBox txtClientPort;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblClientStatus;
        private System.Windows.Forms.ComboBox comboStockerName;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnTimerToggle;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.TextBox txtTimerInterval;
        private System.Windows.Forms.Label lblTimerSet;
        private System.Windows.Forms.Label lblParticleSpec;
        private System.Windows.Forms.TextBox txt03Value;
        private System.Windows.Forms.TextBox txt05Value;
        private System.Windows.Forms.TextBox txt10Value;
        private System.Windows.Forms.TextBox txt03Spec;
        private System.Windows.Forms.TextBox txt05Spec;
        private System.Windows.Forms.TextBox txt10Spec;
        private System.Windows.Forms.Label lbl03um;
        private System.Windows.Forms.Label lbl05um;
        private System.Windows.Forms.Label lbl10um;
        private System.Windows.Forms.Label lbl03umVal;
        private System.Windows.Forms.Label lbl05umVal;
        private System.Windows.Forms.Label lbl10umVal;
        private System.Windows.Forms.Panel indicator03;
        private System.Windows.Forms.Panel indicator05;
        private System.Windows.Forms.Panel indicator10;
        private System.Windows.Forms.PictureBox pictureBoxChart;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
    }
}
