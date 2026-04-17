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
            components = new System.ComponentModel.Container();
            groupBoxMonitor = new GroupBox();
            lblIP = new Label();
            txtMessage = new TextBox();
            txtClientIP = new TextBox();
            lblPort = new Label();
            txtClientPort = new TextBox();
            lblStatus = new Label();
            lblClientStatus = new Label();
            groupBoxStocker = new GroupBox();
            comboStockerName = new ComboBox();
            btnConnect = new Button();
            btnSend = new Button();
            btnDisconnect = new Button();
            btnTimerToggle = new Button();
            lblTimerSet = new Label();
            txtTimerInterval = new TextBox();
            lblParticleSpec = new Label();
            lbl03um = new Label();
            txt03Spec = new TextBox();
            lbl05um = new Label();
            txt05Spec = new TextBox();
            lbl10um = new Label();
            txt10Spec = new TextBox();
            lbl03umVal = new Label();
            txt03Value = new TextBox();
            lbl05umVal = new Label();
            txt05Value = new TextBox();
            lbl10umVal = new Label();
            txt10Value = new TextBox();
            indicator03 = new Panel();
            indicator05 = new Panel();
            indicator10 = new Panel();
            groupBoxChart = new GroupBox();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            timer3 = new System.Windows.Forms.Timer(components);
            lblTime_Main = new Label();
            timer4 = new System.Windows.Forms.Timer(components);
            groupBoxMonitor.SuspendLayout();
            groupBoxStocker.SuspendLayout();
            groupBoxChart.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxMonitor
            // 
            groupBoxMonitor.Controls.Add(lblTime_Main);
            groupBoxMonitor.Controls.Add(lblIP);
            groupBoxMonitor.Controls.Add(txtMessage);
            groupBoxMonitor.Controls.Add(txtClientIP);
            groupBoxMonitor.Controls.Add(lblPort);
            groupBoxMonitor.Controls.Add(txtClientPort);
            groupBoxMonitor.Controls.Add(lblStatus);
            groupBoxMonitor.Controls.Add(lblClientStatus);
            groupBoxMonitor.Controls.Add(groupBoxStocker);
            groupBoxMonitor.Controls.Add(btnConnect);
            groupBoxMonitor.Controls.Add(btnSend);
            groupBoxMonitor.Controls.Add(btnDisconnect);
            groupBoxMonitor.Controls.Add(btnTimerToggle);
            groupBoxMonitor.Controls.Add(lblTimerSet);
            groupBoxMonitor.Controls.Add(txtTimerInterval);
            groupBoxMonitor.Controls.Add(lblParticleSpec);
            groupBoxMonitor.Controls.Add(lbl03um);
            groupBoxMonitor.Controls.Add(txt03Spec);
            groupBoxMonitor.Controls.Add(lbl05um);
            groupBoxMonitor.Controls.Add(txt05Spec);
            groupBoxMonitor.Controls.Add(lbl10um);
            groupBoxMonitor.Controls.Add(txt10Spec);
            groupBoxMonitor.Controls.Add(lbl03umVal);
            groupBoxMonitor.Controls.Add(txt03Value);
            groupBoxMonitor.Controls.Add(lbl05umVal);
            groupBoxMonitor.Controls.Add(txt05Value);
            groupBoxMonitor.Controls.Add(lbl10umVal);
            groupBoxMonitor.Controls.Add(txt10Value);
            groupBoxMonitor.Controls.Add(indicator03);
            groupBoxMonitor.Controls.Add(indicator05);
            groupBoxMonitor.Controls.Add(indicator10);
            groupBoxMonitor.Dock = DockStyle.Top;
            groupBoxMonitor.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBoxMonitor.Location = new Point(0, 0);
            groupBoxMonitor.Name = "groupBoxMonitor";
            groupBoxMonitor.Size = new Size(1059, 288);
            groupBoxMonitor.TabIndex = 0;
            groupBoxMonitor.TabStop = false;
            groupBoxMonitor.Text = "Parameter Setting";
            // 
            // lblIP
            // 
            lblIP.AutoSize = true;
            lblIP.Location = new Point(15, 25);
            lblIP.Name = "lblIP";
            lblIP.Size = new Size(95, 15);
            lblIP.TabIndex = 0;
            lblIP.Text = "IP to connect to";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 131);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.ReadOnly = true;
            txtMessage.Size = new Size(997, 43);
            txtMessage.TabIndex = 11;
            // 
            // txtClientIP
            // 
            txtClientIP.Location = new Point(147, 20);
            txtClientIP.Name = "txtClientIP";
            txtClientIP.Size = new Size(194, 23);
            txtClientIP.TabIndex = 1;
            txtClientIP.Text = "192.168.1.99";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(15, 62);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(95, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Connect to Port";
            // 
            // txtClientPort
            // 
            txtClientPort.Location = new Point(147, 57);
            txtClientPort.Name = "txtClientPort";
            txtClientPort.Size = new Size(194, 23);
            txtClientPort.TabIndex = 3;
            txtClientPort.Text = "2323";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 98);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(41, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Status";
            // 
            // lblClientStatus
            // 
            lblClientStatus.AutoSize = true;
            lblClientStatus.Location = new Point(147, 98);
            lblClientStatus.Name = "lblClientStatus";
            lblClientStatus.Size = new Size(94, 15);
            lblClientStatus.TabIndex = 5;
            lblClientStatus.Text = "Not Connected";
            // 
            // groupBoxStocker
            // 
            groupBoxStocker.Controls.Add(comboStockerName);
            groupBoxStocker.Location = new Point(288, 180);
            groupBoxStocker.Name = "groupBoxStocker";
            groupBoxStocker.Size = new Size(158, 98);
            groupBoxStocker.TabIndex = 6;
            groupBoxStocker.TabStop = false;
            groupBoxStocker.Text = "Stocker Name";
            // 
            // comboStockerName
            // 
            comboStockerName.Location = new Point(15, 36);
            comboStockerName.Name = "comboStockerName";
            comboStockerName.Size = new Size(110, 23);
            comboStockerName.TabIndex = 0;
            comboStockerName.SelectedIndexChanged += ComboStockerName_SelectedIndexChanged;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(147, 193);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(122, 38);
            btnConnect.TabIndex = 7;
            btnConnect.Text = "Connect";
            btnConnect.Click += BtnConnect_Click;
            // 
            // btnSend
            // 
            btnSend.Enabled = false;
            btnSend.Location = new Point(15, 193);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(122, 38);
            btnSend.TabIndex = 8;
            btnSend.Text = "Send";
            btnSend.Click += BtnSend_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Enabled = false;
            btnDisconnect.Location = new Point(144, 240);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(122, 38);
            btnDisconnect.TabIndex = 9;
            btnDisconnect.Text = "Connect Close";
            btnDisconnect.Click += BtnDisconnect_Click;
            // 
            // btnTimerToggle
            // 
            btnTimerToggle.Enabled = false;
            btnTimerToggle.Location = new Point(12, 240);
            btnTimerToggle.Name = "btnTimerToggle";
            btnTimerToggle.Size = new Size(122, 38);
            btnTimerToggle.TabIndex = 10;
            btnTimerToggle.Text = "Timer Disable";
            btnTimerToggle.Click += BtnTimerToggle_Click;
            // 
            // lblTimerSet
            // 
            lblTimerSet.AutoSize = true;
            lblTimerSet.Location = new Point(373, 44);
            lblTimerSet.Name = "lblTimerSet";
            lblTimerSet.Size = new Size(90, 15);
            lblTimerSet.TabIndex = 12;
            lblTimerSet.Text = "Timer Set (ms):";
            // 
            // txtTimerInterval
            // 
            txtTimerInterval.Location = new Point(493, 44);
            txtTimerInterval.Name = "txtTimerInterval";
            txtTimerInterval.Size = new Size(86, 23);
            txtTimerInterval.TabIndex = 13;
            txtTimerInterval.Text = "60000";
            // 
            // lblParticleSpec
            // 
            lblParticleSpec.AutoSize = true;
            lblParticleSpec.Location = new Point(664, 28);
            lblParticleSpec.Name = "lblParticleSpec";
            lblParticleSpec.Size = new Size(83, 15);
            lblParticleSpec.TabIndex = 14;
            lblParticleSpec.Text = "Particle SPEC:";
            // 
            // lbl03um
            // 
            lbl03um.AutoSize = true;
            lbl03um.Location = new Point(753, 28);
            lbl03um.Name = "lbl03um";
            lbl03um.Size = new Size(45, 15);
            lbl03um.TabIndex = 15;
            lbl03um.Text = "0.3 um";
            // 
            // txt03Spec
            // 
            txt03Spec.Location = new Point(804, 24);
            txt03Spec.Name = "txt03Spec";
            txt03Spec.Size = new Size(86, 23);
            txt03Spec.TabIndex = 16;
            txt03Spec.Text = "30";
            // 
            // lbl05um
            // 
            lbl05um.AutoSize = true;
            lbl05um.Location = new Point(753, 52);
            lbl05um.Name = "lbl05um";
            lbl05um.Size = new Size(45, 15);
            lbl05um.TabIndex = 17;
            lbl05um.Text = "0.5 um";
            // 
            // txt05Spec
            // 
            txt05Spec.Location = new Point(804, 48);
            txt05Spec.Name = "txt05Spec";
            txt05Spec.Size = new Size(86, 23);
            txt05Spec.TabIndex = 18;
            txt05Spec.Text = "10";
            // 
            // lbl10um
            // 
            lbl10um.AutoSize = true;
            lbl10um.Location = new Point(753, 76);
            lbl10um.Name = "lbl10um";
            lbl10um.Size = new Size(45, 15);
            lbl10um.TabIndex = 19;
            lbl10um.Text = "1.0 um";
            // 
            // txt10Spec
            // 
            txt10Spec.Location = new Point(804, 72);
            txt10Spec.Name = "txt10Spec";
            txt10Spec.Size = new Size(86, 23);
            txt10Spec.TabIndex = 20;
            txt10Spec.Text = "1";
            // 
            // lbl03umVal
            // 
            lbl03umVal.AutoSize = true;
            lbl03umVal.Location = new Point(825, 180);
            lbl03umVal.Name = "lbl03umVal";
            lbl03umVal.Size = new Size(45, 15);
            lbl03umVal.TabIndex = 21;
            lbl03umVal.Text = "0.3 um";
            // 
            // txt03Value
            // 
            txt03Value.Location = new Point(888, 180);
            txt03Value.Name = "txt03Value";
            txt03Value.ReadOnly = true;
            txt03Value.Size = new Size(86, 23);
            txt03Value.TabIndex = 22;
            txt03Value.Text = "0";
            // 
            // lbl05umVal
            // 
            lbl05umVal.AutoSize = true;
            lbl05umVal.Location = new Point(825, 216);
            lbl05umVal.Name = "lbl05umVal";
            lbl05umVal.Size = new Size(45, 15);
            lbl05umVal.TabIndex = 23;
            lbl05umVal.Text = "0.5 um";
            // 
            // txt05Value
            // 
            txt05Value.Location = new Point(888, 216);
            txt05Value.Name = "txt05Value";
            txt05Value.ReadOnly = true;
            txt05Value.Size = new Size(86, 23);
            txt05Value.TabIndex = 24;
            txt05Value.Text = "0";
            // 
            // lbl10umVal
            // 
            lbl10umVal.AutoSize = true;
            lbl10umVal.Location = new Point(825, 252);
            lbl10umVal.Name = "lbl10umVal";
            lbl10umVal.Size = new Size(45, 15);
            lbl10umVal.TabIndex = 25;
            lbl10umVal.Text = "1.0 um";
            // 
            // txt10Value
            // 
            txt10Value.Location = new Point(888, 252);
            txt10Value.Name = "txt10Value";
            txt10Value.ReadOnly = true;
            txt10Value.Size = new Size(86, 23);
            txt10Value.TabIndex = 26;
            txt10Value.Text = "0";
            // 
            // indicator03
            // 
            indicator03.BackColor = Color.Green;
            indicator03.Location = new Point(984, 180);
            indicator03.Name = "indicator03";
            indicator03.Size = new Size(25, 25);
            indicator03.TabIndex = 27;
            // 
            // indicator05
            // 
            indicator05.BackColor = Color.Green;
            indicator05.Location = new Point(984, 216);
            indicator05.Name = "indicator05";
            indicator05.Size = new Size(25, 25);
            indicator05.TabIndex = 28;
            // 
            // indicator10
            // 
            indicator10.BackColor = Color.Green;
            indicator10.Location = new Point(984, 252);
            indicator10.Name = "indicator10";
            indicator10.Size = new Size(25, 25);
            indicator10.TabIndex = 29;
            // 
            // groupBoxChart
            // 
            groupBoxChart.Controls.Add(formsPlot1);
            groupBoxChart.Location = new Point(0, 307);
            groupBoxChart.Name = "groupBoxChart";
            groupBoxChart.Size = new Size(1059, 426);
            groupBoxChart.TabIndex = 1;
            groupBoxChart.TabStop = false;
            groupBoxChart.Text = "Monitor Chart";
            // 
            // formsPlot1
            // 
            formsPlot1.Dock = DockStyle.Fill;
            formsPlot1.Location = new Point(3, 19);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(1053, 404);
            formsPlot1.TabIndex = 1;
            // 
            // timer1
            // 
            timer1.Interval = 5000;
            timer1.Tick += Timer1_Tick;
            // 
            // timer2
            // 
            timer2.Interval = 5000;
            timer2.Tick += Timer2_Tick;
            // 
            // timer3
            // 
            timer3.Tick += Timer3_Tick;
            // 
            // lblTime_Main
            // 
            lblTime_Main.AutoSize = true;
            lblTime_Main.Location = new Point(901, 19);
            lblTime_Main.Name = "lblTime_Main";
            lblTime_Main.Size = new Size(42, 15);
            lblTime_Main.TabIndex = 30;
            lblTime_Main.Text = "label1";
            // 
            // timer4
            // 
            timer4.Interval = 1000;
            timer4.Tick += timer4_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 732);
            Controls.Add(groupBoxMonitor);
            Controls.Add(groupBoxChart);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Particle Monitor Client V1.0";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            groupBoxMonitor.ResumeLayout(false);
            groupBoxMonitor.PerformLayout();
            groupBoxStocker.ResumeLayout(false);
            groupBoxChart.ResumeLayout(false);
            ResumeLayout(false);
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
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer timer3;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private Label lblTime_Main;
        private System.Windows.Forms.Timer timer4;
    }
}
