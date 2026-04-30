
using Particle.Forms;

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
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            timer3 = new System.Windows.Forms.Timer(components);
            timer4 = new System.Windows.Forms.Timer(components);
            groupBoxParameter = new GroupBox();
            txtConnectPort = new TextBox();
            comboStockerName = new ComboBox();
            lblParticleStatus = new Label();
            lblConnectPort = new Label();
            txtClientIP = new TextBox();
            lblParticleIP = new Label();
            btnConnect = new Button();
            btnTimerToggle = new Button();
            lblClientStatus = new Label();
            groupBoxStocker = new GroupBox();
            statusIndicator_Connect = new StatusIndicator();
            groupBoxSpec = new GroupBox();
            txt10Spec = new TextBox();
            lblSpec10 = new Label();
            txt05Spec = new TextBox();
            lblSpec05 = new Label();
            txt03Spec = new TextBox();
            lblSpec03 = new Label();
            lblTimerSet = new Label();
            txtTimerInterval = new TextBox();
            lblTimerUnit = new Label();
            btnSend = new Button();
            btnTimerDisable = new Button();
            groupBoxFunction = new GroupBox();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            txtMessage = new TextBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            groupBoxCurrentValues = new GroupBox();
            lbl03umVal = new Label();
            txt03Value = new TextBox();
            lbl05umVal = new Label();
            txt05Value = new TextBox();
            lbl10umVal = new Label();
            txt10Value = new TextBox();
            indicator03 = new Panel();
            statusIndicator03 = new StatusIndicator();
            indicator10 = new Panel();
            statusIndicator10 = new StatusIndicator();
            indicator05 = new Panel();
            statusIndicator05 = new StatusIndicator();
            tabPage2 = new TabPage();
            queryPage1 = new QueryPage();
            groupBoxParameter.SuspendLayout();
            groupBoxStocker.SuspendLayout();
            groupBoxSpec.SuspendLayout();
            groupBoxFunction.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBoxCurrentValues.SuspendLayout();
            indicator03.SuspendLayout();
            indicator10.SuspendLayout();
            indicator05.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Interval = 6000;
            timer1.Tick += Timer1_Tick;
            // 
            // timer2
            // 
            timer2.Tick += Timer2_Tick;
            // 
            // timer3
            // 
            timer3.Tick += Timer3_Tick;
            // 
            // timer4
            // 
            timer4.Tick += timer4_Tick;
            // 
            // groupBoxParameter
            // 
            groupBoxParameter.BackColor = Color.WhiteSmoke;
            groupBoxParameter.Controls.Add(txtConnectPort);
            groupBoxParameter.Controls.Add(comboStockerName);
            groupBoxParameter.Controls.Add(lblParticleStatus);
            groupBoxParameter.Controls.Add(lblConnectPort);
            groupBoxParameter.Controls.Add(txtClientIP);
            groupBoxParameter.Controls.Add(lblParticleIP);
            groupBoxParameter.Controls.Add(btnConnect);
            groupBoxParameter.Controls.Add(btnTimerToggle);
            groupBoxParameter.Location = new Point(6, 20);
            groupBoxParameter.Name = "groupBoxParameter";
            groupBoxParameter.Padding = new Padding(10, 8, 10, 8);
            groupBoxParameter.Size = new Size(277, 138);
            groupBoxParameter.TabIndex = 0;
            groupBoxParameter.TabStop = false;
            groupBoxParameter.Text = "Communication Setting";
            // 
            // txtConnectPort
            // 
            txtConnectPort.BorderStyle = BorderStyle.FixedSingle;
            txtConnectPort.Location = new Point(134, 82);
            txtConnectPort.Name = "txtConnectPort";
            txtConnectPort.Size = new Size(120, 23);
            txtConnectPort.TabIndex = 2;
            txtConnectPort.Text = "2323";
            // 
            // comboStockerName
            // 
            comboStockerName.DropDownStyle = ComboBoxStyle.DropDownList;
            comboStockerName.FormattingEnabled = true;
            comboStockerName.Items.AddRange(new object[] { "\"\"" });
            comboStockerName.Location = new Point(134, 20);
            comboStockerName.Name = "comboStockerName";
            comboStockerName.Size = new Size(120, 23);
            comboStockerName.TabIndex = 0;
            comboStockerName.SelectedIndexChanged += ComboStockerName_SelectedIndexChanged;
            // 
            // lblParticleStatus
            // 
            lblParticleStatus.Location = new Point(17, 20);
            lblParticleStatus.Name = "lblParticleStatus";
            lblParticleStatus.Size = new Size(100, 23);
            lblParticleStatus.TabIndex = 1;
            lblParticleStatus.Text = "Stocker Name.";
            lblParticleStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblConnectPort
            // 
            lblConnectPort.Location = new Point(15, 82);
            lblConnectPort.Name = "lblConnectPort";
            lblConnectPort.Size = new Size(106, 23);
            lblConnectPort.TabIndex = 3;
            lblConnectPort.Text = "Connect Port No. ";
            lblConnectPort.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtClientIP
            // 
            txtClientIP.BorderStyle = BorderStyle.FixedSingle;
            txtClientIP.Location = new Point(134, 51);
            txtClientIP.Name = "txtClientIP";
            txtClientIP.Size = new Size(120, 23);
            txtClientIP.TabIndex = 4;
            txtClientIP.Text = "192.168.1.99";
            // 
            // lblParticleIP
            // 
            lblParticleIP.Location = new Point(17, 51);
            lblParticleIP.Name = "lblParticleIP";
            lblParticleIP.Size = new Size(100, 23);
            lblParticleIP.TabIndex = 5;
            lblParticleIP.Text = "Particle IP No. ";
            lblParticleIP.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnConnect
            // 
            btnConnect.BackColor = Color.FromArgb(37, 99, 235);
            btnConnect.FlatAppearance.BorderSize = 0;
            btnConnect.FlatStyle = FlatStyle.Flat;
            btnConnect.ForeColor = Color.White;
            btnConnect.Location = new Point(8, 110);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(120, 25);
            btnConnect.TabIndex = 14;
            btnConnect.Text = "Connect";
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += BtnConnect_Click;
            // 
            // btnTimerToggle
            // 
            btnTimerToggle.BackColor = Color.FromArgb(75, 85, 99);
            btnTimerToggle.FlatAppearance.BorderSize = 0;
            btnTimerToggle.FlatStyle = FlatStyle.Flat;
            btnTimerToggle.ForeColor = Color.White;
            btnTimerToggle.Location = new Point(134, 110);
            btnTimerToggle.Name = "btnTimerToggle";
            btnTimerToggle.Size = new Size(120, 25);
            btnTimerToggle.TabIndex = 12;
            btnTimerToggle.Text = "Connect Close";
            btnTimerToggle.UseVisualStyleBackColor = false;
            btnTimerToggle.Click += BtnDisconnect_Click;
            // 
            // lblClientStatus
            // 
            lblClientStatus.Location = new Point(0, 96);
            lblClientStatus.Name = "lblClientStatus";
            lblClientStatus.Size = new Size(120, 23);
            lblClientStatus.TabIndex = 0;
            lblClientStatus.Text = "Not Connected";
            lblClientStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxStocker
            // 
            groupBoxStocker.BackColor = Color.WhiteSmoke;
            groupBoxStocker.Controls.Add(lblClientStatus);
            groupBoxStocker.Controls.Add(statusIndicator_Connect);
            groupBoxStocker.Location = new Point(312, 20);
            groupBoxStocker.Name = "groupBoxStocker";
            groupBoxStocker.Padding = new Padding(10, 8, 10, 8);
            groupBoxStocker.Size = new Size(120, 138);
            groupBoxStocker.TabIndex = 1;
            groupBoxStocker.TabStop = false;
            groupBoxStocker.Text = "Connect Status";
            // 
            // statusIndicator_Connect
            // 
            statusIndicator_Connect.BackColor = Color.Transparent;
            statusIndicator_Connect.Location = new Point(16, 22);
            statusIndicator_Connect.Name = "statusIndicator_Connect";
            statusIndicator_Connect.Size = new Size(83, 74);
            statusIndicator_Connect.Status = LightStatus.Disconnected;
            statusIndicator_Connect.TabIndex = 1;
            statusIndicator_Connect.Text = "statusIndicator1";
            // 
            // groupBoxSpec
            // 
            groupBoxSpec.BackColor = Color.WhiteSmoke;
            groupBoxSpec.Controls.Add(txt10Spec);
            groupBoxSpec.Controls.Add(lblSpec10);
            groupBoxSpec.Controls.Add(txt05Spec);
            groupBoxSpec.Controls.Add(lblSpec05);
            groupBoxSpec.Controls.Add(txt03Spec);
            groupBoxSpec.Controls.Add(lblSpec03);
            groupBoxSpec.Location = new Point(457, 20);
            groupBoxSpec.Name = "groupBoxSpec";
            groupBoxSpec.Padding = new Padding(10, 8, 10, 8);
            groupBoxSpec.Size = new Size(171, 138);
            groupBoxSpec.TabIndex = 2;
            groupBoxSpec.TabStop = false;
            groupBoxSpec.Text = "Threshold Setting";
            // 
            // txt10Spec
            // 
            txt10Spec.BorderStyle = BorderStyle.FixedSingle;
            txt10Spec.Location = new Point(74, 93);
            txt10Spec.Name = "txt10Spec";
            txt10Spec.Size = new Size(80, 23);
            txt10Spec.TabIndex = 0;
            txt10Spec.Text = "1";
            // 
            // lblSpec10
            // 
            lblSpec10.Location = new Point(14, 96);
            lblSpec10.Name = "lblSpec10";
            lblSpec10.Size = new Size(54, 23);
            lblSpec10.TabIndex = 1;
            lblSpec10.Text = "1.0 um";
            // 
            // txt05Spec
            // 
            txt05Spec.BorderStyle = BorderStyle.FixedSingle;
            txt05Spec.Location = new Point(74, 63);
            txt05Spec.Name = "txt05Spec";
            txt05Spec.Size = new Size(80, 23);
            txt05Spec.TabIndex = 2;
            txt05Spec.Text = "10";
            // 
            // lblSpec05
            // 
            lblSpec05.Location = new Point(14, 66);
            lblSpec05.Name = "lblSpec05";
            lblSpec05.Size = new Size(54, 23);
            lblSpec05.TabIndex = 3;
            lblSpec05.Text = "0.5 um";
            // 
            // txt03Spec
            // 
            txt03Spec.BorderStyle = BorderStyle.FixedSingle;
            txt03Spec.Location = new Point(74, 33);
            txt03Spec.Name = "txt03Spec";
            txt03Spec.Size = new Size(80, 23);
            txt03Spec.TabIndex = 4;
            txt03Spec.Text = "30";
            // 
            // lblSpec03
            // 
            lblSpec03.Location = new Point(14, 36);
            lblSpec03.Name = "lblSpec03";
            lblSpec03.Size = new Size(54, 23);
            lblSpec03.TabIndex = 5;
            lblSpec03.Text = "0.3 um";
            // 
            // lblTimerSet
            // 
            lblTimerSet.Location = new Point(6, 22);
            lblTimerSet.Name = "lblTimerSet";
            lblTimerSet.Size = new Size(130, 23);
            lblTimerSet.TabIndex = 16;
            lblTimerSet.Text = "Monitor Time  (sec) :";
            lblTimerSet.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTimerInterval
            // 
            txtTimerInterval.BorderStyle = BorderStyle.FixedSingle;
            txtTimerInterval.Location = new Point(169, 20);
            txtTimerInterval.Name = "txtTimerInterval";
            txtTimerInterval.Size = new Size(80, 23);
            txtTimerInterval.TabIndex = 17;
            txtTimerInterval.Text = "60000";
            // 
            // lblTimerUnit
            // 
            lblTimerUnit.Location = new Point(0, 0);
            lblTimerUnit.Name = "lblTimerUnit";
            lblTimerUnit.Size = new Size(100, 23);
            lblTimerUnit.TabIndex = 0;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.FromArgb(37, 99, 235);
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(13, 93);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(112, 23);
            btnSend.TabIndex = 15;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += BtnSend_Click;
            // 
            // btnTimerDisable
            // 
            btnTimerDisable.BackColor = Color.FromArgb(75, 85, 99);
            btnTimerDisable.FlatAppearance.BorderSize = 0;
            btnTimerDisable.FlatStyle = FlatStyle.Flat;
            btnTimerDisable.ForeColor = Color.White;
            btnTimerDisable.Location = new Point(144, 93);
            btnTimerDisable.Name = "btnTimerDisable";
            btnTimerDisable.Size = new Size(105, 23);
            btnTimerDisable.TabIndex = 13;
            btnTimerDisable.Text = "Timer Disable";
            btnTimerDisable.UseVisualStyleBackColor = false;
            btnTimerDisable.Click += BtnTimerToggle_Click;
            // 
            // groupBoxFunction
            // 
            groupBoxFunction.BackColor = Color.WhiteSmoke;
            groupBoxFunction.Controls.Add(btnSend);
            groupBoxFunction.Controls.Add(btnTimerDisable);
            groupBoxFunction.Controls.Add(lblTimerSet);
            groupBoxFunction.Controls.Add(txtTimerInterval);
            groupBoxFunction.Location = new Point(651, 20);
            groupBoxFunction.Name = "groupBoxFunction";
            groupBoxFunction.Padding = new Padding(10, 8, 10, 8);
            groupBoxFunction.Size = new Size(262, 138);
            groupBoxFunction.TabIndex = 11;
            groupBoxFunction.TabStop = false;
            groupBoxFunction.Text = "System Command";
            // 
            // formsPlot1
            // 
            formsPlot1.Location = new Point(3, 224);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(1159, 395);
            formsPlot1.TabIndex = 10;
            // 
            // txtMessage
            // 
            txtMessage.BackColor = Color.WhiteSmoke;
            txtMessage.BorderStyle = BorderStyle.FixedSingle;
            txtMessage.Location = new Point(6, 170);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(1145, 23);
            txtMessage.TabIndex = 18;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1173, 650);
            tabControl1.TabIndex = 19;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(243, 244, 246);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(formsPlot1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1165, 622);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Monitor";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(groupBoxCurrentValues);
            groupBox1.Controls.Add(txtMessage);
            groupBox1.Controls.Add(groupBoxStocker);
            groupBox1.Controls.Add(groupBoxSpec);
            groupBox1.Controls.Add(groupBoxFunction);
            groupBox1.Controls.Add(groupBoxParameter);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(10, 8, 10, 8);
            groupBox1.Size = new Size(1159, 215);
            groupBox1.TabIndex = 19;
            groupBox1.TabStop = false;
            groupBox1.Text = "Realtime Monitor";
            // 
            // groupBoxCurrentValues
            // 
            groupBoxCurrentValues.BackColor = Color.WhiteSmoke;
            groupBoxCurrentValues.Controls.Add(lbl03umVal);
            groupBoxCurrentValues.Controls.Add(txt03Value);
            groupBoxCurrentValues.Controls.Add(lbl05umVal);
            groupBoxCurrentValues.Controls.Add(txt05Value);
            groupBoxCurrentValues.Controls.Add(lbl10umVal);
            groupBoxCurrentValues.Controls.Add(txt10Value);
            groupBoxCurrentValues.Controls.Add(indicator03);
            groupBoxCurrentValues.Controls.Add(indicator10);
            groupBoxCurrentValues.Controls.Add(indicator05);
            groupBoxCurrentValues.Location = new Point(937, 20);
            groupBoxCurrentValues.Name = "groupBoxCurrentValues";
            groupBoxCurrentValues.Padding = new Padding(10, 8, 10, 8);
            groupBoxCurrentValues.Size = new Size(214, 138);
            groupBoxCurrentValues.TabIndex = 39;
            groupBoxCurrentValues.TabStop = false;
            groupBoxCurrentValues.Text = "Current Values";
            // 
            // lbl03umVal
            // 
            lbl03umVal.AutoSize = true;
            lbl03umVal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl03umVal.Location = new Point(16, 33);
            lbl03umVal.Name = "lbl03umVal";
            lbl03umVal.Size = new Size(45, 15);
            lbl03umVal.TabIndex = 30;
            lbl03umVal.Text = "0.3 um";
            // 
            // txt03Value
            // 
            txt03Value.BorderStyle = BorderStyle.FixedSingle;
            txt03Value.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txt03Value.Location = new Point(81, 30);
            txt03Value.Name = "txt03Value";
            txt03Value.ReadOnly = true;
            txt03Value.Size = new Size(83, 23);
            txt03Value.TabIndex = 31;
            txt03Value.Text = "0";
            // 
            // lbl05umVal
            // 
            lbl05umVal.AutoSize = true;
            lbl05umVal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl05umVal.Location = new Point(16, 66);
            lbl05umVal.Name = "lbl05umVal";
            lbl05umVal.Size = new Size(45, 15);
            lbl05umVal.TabIndex = 32;
            lbl05umVal.Text = "0.5 um";
            // 
            // txt05Value
            // 
            txt05Value.BorderStyle = BorderStyle.FixedSingle;
            txt05Value.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txt05Value.Location = new Point(81, 63);
            txt05Value.Name = "txt05Value";
            txt05Value.ReadOnly = true;
            txt05Value.Size = new Size(83, 23);
            txt05Value.TabIndex = 33;
            txt05Value.Text = "0";
            // 
            // lbl10umVal
            // 
            lbl10umVal.AutoSize = true;
            lbl10umVal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl10umVal.Location = new Point(16, 99);
            lbl10umVal.Name = "lbl10umVal";
            lbl10umVal.Size = new Size(45, 15);
            lbl10umVal.TabIndex = 34;
            lbl10umVal.Text = "1.0 um";
            // 
            // txt10Value
            // 
            txt10Value.BorderStyle = BorderStyle.FixedSingle;
            txt10Value.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txt10Value.Location = new Point(81, 96);
            txt10Value.Name = "txt10Value";
            txt10Value.ReadOnly = true;
            txt10Value.Size = new Size(83, 23);
            txt10Value.TabIndex = 35;
            txt10Value.Text = "0";
            // 
            // indicator03
            // 
            indicator03.BackColor = Color.Transparent;
            indicator03.Controls.Add(statusIndicator03);
            indicator03.Location = new Point(174, 29);
            indicator03.Name = "indicator03";
            indicator03.Size = new Size(25, 25);
            indicator03.TabIndex = 36;
            // 
            // statusIndicator03
            // 
            statusIndicator03.BackColor = Color.Transparent;
            statusIndicator03.Location = new Point(1, 0);
            statusIndicator03.Name = "statusIndicator03";
            statusIndicator03.Size = new Size(24, 24);
            statusIndicator03.Status = LightStatus.Disconnected;
            statusIndicator03.TabIndex = 39;
            statusIndicator03.Text = "statusIndicator1";
            // 
            // indicator10
            // 
            indicator10.BackColor = Color.Transparent;
            indicator10.Controls.Add(statusIndicator10);
            indicator10.Location = new Point(174, 95);
            indicator10.Name = "indicator10";
            indicator10.Size = new Size(25, 25);
            indicator10.TabIndex = 38;
            // 
            // statusIndicator10
            // 
            statusIndicator10.BackColor = Color.Transparent;
            statusIndicator10.Location = new Point(1, 0);
            statusIndicator10.Name = "statusIndicator10";
            statusIndicator10.Size = new Size(24, 24);
            statusIndicator10.Status = LightStatus.Disconnected;
            statusIndicator10.TabIndex = 39;
            statusIndicator10.Text = "statusIndicator1";
            // 
            // indicator05
            // 
            indicator05.BackColor = Color.Transparent;
            indicator05.Controls.Add(statusIndicator05);
            indicator05.Location = new Point(174, 62);
            indicator05.Name = "indicator05";
            indicator05.Size = new Size(25, 25);
            indicator05.TabIndex = 37;
            // 
            // statusIndicator05
            // 
            statusIndicator05.BackColor = Color.Transparent;
            statusIndicator05.Location = new Point(1, 1);
            statusIndicator05.Name = "statusIndicator05";
            statusIndicator05.Size = new Size(24, 24);
            statusIndicator05.Status = LightStatus.Disconnected;
            statusIndicator05.TabIndex = 39;
            statusIndicator05.Text = "statusIndicator1";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(queryPage1);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1165, 622);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Query";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // queryPage1
            // 
            queryPage1.Dock = DockStyle.Fill;
            queryPage1.Location = new Point(3, 3);
            queryPage1.Name = "queryPage1";
            queryPage1.Padding = new Padding(3);
            queryPage1.Size = new Size(1159, 616);
            queryPage1.TabIndex = 0;
            queryPage1.Load += queryPage1_Load;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1173, 650);
            Controls.Add(tabControl1);
            Name = "MainForm";
            Text = "Particle Monitor";
            Load += MainForm_Load;
            groupBoxParameter.ResumeLayout(false);
            groupBoxParameter.PerformLayout();
            groupBoxStocker.ResumeLayout(false);
            groupBoxSpec.ResumeLayout(false);
            groupBoxSpec.PerformLayout();
            groupBoxFunction.ResumeLayout(false);
            groupBoxFunction.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxCurrentValues.ResumeLayout(false);
            groupBoxCurrentValues.PerformLayout();
            indicator03.ResumeLayout(false);
            indicator10.ResumeLayout(false);
            indicator05.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Control declarations
        private System.Windows.Forms.GroupBox groupBoxMonitor;
        private System.Windows.Forms.GroupBox groupBoxChart;
        private System.Windows.Forms.GroupBox groupBoxStocker;
        private System.Windows.Forms.TextBox txtClientIP;
      ///  private System.Windows.Forms.TextBox txtClientPort;
        private System.Windows.Forms.Label lblIP;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblClientStatus;
      //  private System.Windows.Forms.Label lblClientStatus;
      //  private System.Windows.Forms.ComboBox comboStockerName;
        private System.Windows.Forms.Button btnConnect;
      //  private System.Windows.Forms.Button btnDisconnect;
      //  private System.Windows.Forms.Button btnTimerToggle;
        private System.Windows.Forms.Button btnSend;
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
        // 在 Form1.Designer.cs 類別的最下方
        //private ScottPlot.FormsPlot formsPlot1;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private System.Windows.Forms.Timer timer4;



        private System.Windows.Forms.GroupBox groupBoxParameter;
        private System.Windows.Forms.Label lblParticleIP;
      //  private System.Windows.Forms.TextBox txtClientIP;
        private System.Windows.Forms.Label lblConnectPort;
        private System.Windows.Forms.TextBox txtConnectPort;
        private System.Windows.Forms.Label lblParticleStatus;
      //  private System.Windows.Forms.Label lblStatus; // 顯示 "Not Connected" 的 Label
                                                             //  private System.Windows.Forms.GroupBox groupBoxStocker;
        private System.Windows.Forms.ComboBox comboStockerName;
        private System.Windows.Forms.GroupBox groupBoxSpec;
        private System.Windows.Forms.Label lblSpec03;
        private System.Windows.Forms.TextBox txtSpec03;
        private System.Windows.Forms.Label lblSpec05;
        private System.Windows.Forms.TextBox txtSpec05;
        private System.Windows.Forms.Label lblSpec10;
      //  private System.Windows.Forms.TextBox txt10Spec;
        //   private System.Windows.Forms.Label lblTimerSet;
       
        private System.Windows.Forms.Label lblTimerUnit; // (sec)
                                                         //     private System.Windows.Forms.Button btnSend;
                                                         //     private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnTimerDisable;
        private System.Windows.Forms.Button btnTimerToggle;
        private System.Windows.Forms.GroupBox groupBoxFunction; // 右下角的空 GroupBox
                                                                //      private ScottPlot.WinForms.FormsPlot formsPlot1; // 確保類型正確
        //private StatusIndicator statusIndicator_Connect; // 這是我們寫的那個 LED
        private TextBox txtMessage;
        private StatusIndicator statusIndicator_Connect;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private GroupBox groupBox1;
        private GroupBox groupBoxCurrentValues;
        private StatusIndicator statusIndicator03;
        private StatusIndicator statusIndicator10;
        private StatusIndicator statusIndicator05;
        private QueryPage queryPage1;
        //  private TextBox txtMessage;
        //   private StatusIndicator statusIndicator1;
    }
}
