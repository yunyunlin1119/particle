namespace Particle.Forms
{
    partial class QueryPage : System.Windows.Forms.UserControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            groupBoxQuery = new GroupBox();
            dtpEndTime = new DateTimePicker();
            dtpStartTime = new DateTimePicker();
            cmbStocker = new ComboBox();
            lblEndTime = new Label();
            lblStartTime = new Label();
            lblStocker = new Label();
            btnQuery = new Button();
            btnExport = new Button();
            groupBoxSettings = new GroupBox();
            lblSpec10 = new Label();
            txtSpec10 = new TextBox();
            lblSpec05 = new Label();
            txtSpec05 = new TextBox();
            lblSpec03 = new Label();
            txtSpec03 = new TextBox();
            chkShowSpec = new CheckBox();
            chkShowChart = new CheckBox();
            chkShow05 = new CheckBox();
            chkShow10 = new CheckBox();
            dgvData = new DataGridView();
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            lblRecordCount = new Label();
            groupBoxQuery.SuspendLayout();
            groupBoxSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // groupBoxQuery
            // 
            groupBoxQuery.Controls.Add(dtpEndTime);
            groupBoxQuery.Controls.Add(dtpStartTime);
            groupBoxQuery.Controls.Add(cmbStocker);
            groupBoxQuery.Controls.Add(lblEndTime);
            groupBoxQuery.Controls.Add(lblStartTime);
            groupBoxQuery.Controls.Add(lblStocker);
            groupBoxQuery.Controls.Add(btnQuery);
            groupBoxQuery.Controls.Add(btnExport);
            groupBoxQuery.Dock = DockStyle.Top;
            groupBoxQuery.Location = new Point(3, 3);
            groupBoxQuery.Name = "groupBoxQuery";
            groupBoxQuery.Size = new Size(1159, 80);
            groupBoxQuery.TabIndex = 0;
            groupBoxQuery.TabStop = false;
            groupBoxQuery.Text = "Query Settings";
            // 
            // dtpEndTime
            // 
            dtpEndTime.Location = new Point(563, 23);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.Size = new Size(150, 23);
            dtpEndTime.TabIndex = 6;
            // 
            // dtpStartTime
            // 
            dtpStartTime.Location = new Point(310, 23);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(150, 23);
            dtpStartTime.TabIndex = 5;
            // 
            // cmbStocker
            // 
            cmbStocker.FormattingEnabled = true;
            cmbStocker.Location = new Point(80, 23);
            cmbStocker.Name = "cmbStocker";
            cmbStocker.Size = new Size(120, 23);
            cmbStocker.TabIndex = 4;
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Location = new Point(475, 26);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(63, 15);
            lblEndTime.TabIndex = 3;
            lblEndTime.Text = "End Time:";
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Location = new Point(230, 26);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(67, 15);
            lblStartTime.TabIndex = 2;
            lblStartTime.Text = "Start Time:";
            // 
            // lblStocker
            // 
            lblStocker.AutoSize = true;
            lblStocker.Location = new Point(10, 26);
            lblStocker.Name = "lblStocker";
            lblStocker.Size = new Size(52, 15);
            lblStocker.TabIndex = 1;
            lblStocker.Text = "Stocker:";
            // 
            // btnQuery
            // 
            btnQuery.Location = new Point(750, 23);
            btnQuery.Name = "btnQuery";
            btnQuery.Size = new Size(100, 25);
            btnQuery.TabIndex = 7;
            btnQuery.Text = "Query";
            btnQuery.Click += BtnQuery_Click;
            // 
            // btnExport
            // 
            btnExport.Location = new Point(880, 23);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(100, 25);
            btnExport.TabIndex = 8;
            btnExport.Text = "Export Excel";
            btnExport.Click += BtnExport_Click;
            // 
            // groupBoxSettings
            // 
            groupBoxSettings.Controls.Add(lblSpec10);
            groupBoxSettings.Controls.Add(txtSpec10);
            groupBoxSettings.Controls.Add(lblSpec05);
            groupBoxSettings.Controls.Add(txtSpec05);
            groupBoxSettings.Controls.Add(lblSpec03);
            groupBoxSettings.Controls.Add(txtSpec03);
            groupBoxSettings.Controls.Add(chkShowSpec);
            groupBoxSettings.Controls.Add(chkShowChart);
            groupBoxSettings.Controls.Add(chkShow05);
            groupBoxSettings.Controls.Add(chkShow10);
            groupBoxSettings.Dock = DockStyle.Top;
            groupBoxSettings.Location = new Point(3, 83);
            groupBoxSettings.Name = "groupBoxSettings";
            groupBoxSettings.Size = new Size(1159, 80);
            groupBoxSettings.TabIndex = 1;
            groupBoxSettings.TabStop = false;
            groupBoxSettings.Text = "Display Settings";
            // 
            // lblSpec10
            // 
            lblSpec10.AutoSize = true;
            lblSpec10.Location = new Point(640, 50);
            lblSpec10.Name = "lblSpec10";
            lblSpec10.Size = new Size(77, 15);
            lblSpec10.TabIndex = 7;
            lblSpec10.Text = "1.0um SPEC:";
            // 
            // txtSpec10
            // 
            txtSpec10.Location = new Point(730, 47);
            txtSpec10.Name = "txtSpec10";
            txtSpec10.Size = new Size(80, 23);
            txtSpec10.TabIndex = 6;
            txtSpec10.Text = "1";
            txtSpec10.TextChanged += TxtSpec_TextChanged;
            // 
            // lblSpec05
            // 
            lblSpec05.AutoSize = true;
            lblSpec05.Location = new Point(440, 50);
            lblSpec05.Name = "lblSpec05";
            lblSpec05.Size = new Size(77, 15);
            lblSpec05.TabIndex = 5;
            lblSpec05.Text = "0.5um SPEC:";
            // 
            // txtSpec05
            // 
            txtSpec05.Location = new Point(530, 47);
            txtSpec05.Name = "txtSpec05";
            txtSpec05.Size = new Size(80, 23);
            txtSpec05.TabIndex = 4;
            txtSpec05.Text = "10";
            txtSpec05.TextChanged += TxtSpec_TextChanged;
            // 
            // lblSpec03
            // 
            lblSpec03.AutoSize = true;
            lblSpec03.Location = new Point(240, 50);
            lblSpec03.Name = "lblSpec03";
            lblSpec03.Size = new Size(77, 15);
            lblSpec03.TabIndex = 3;
            lblSpec03.Text = "0.3um SPEC:";
            // 
            // txtSpec03
            // 
            txtSpec03.Location = new Point(330, 47);
            txtSpec03.Name = "txtSpec03";
            txtSpec03.Size = new Size(80, 23);
            txtSpec03.TabIndex = 2;
            txtSpec03.Text = "30";
            txtSpec03.TextChanged += TxtSpec_TextChanged;
            // 
            // chkShowSpec
            // 
            chkShowSpec.AutoSize = true;
            chkShowSpec.Checked = true;
            chkShowSpec.CheckState = CheckState.Checked;
            chkShowSpec.Location = new Point(300, 22);
            chkShowSpec.Name = "chkShowSpec";
            chkShowSpec.Size = new Size(115, 19);
            chkShowSpec.TabIndex = 3;
            chkShowSpec.Text = "Show SPEC Line";
            chkShowSpec.CheckedChanged += ChkShowSpec_CheckedChanged;
            // 
            // chkShowChart
            // 
            chkShowChart.AutoSize = true;
            chkShowChart.Checked = true;
            chkShowChart.CheckState = CheckState.Checked;
            chkShowChart.Location = new Point(20, 22);
            chkShowChart.Name = "chkShowChart";
            chkShowChart.Size = new Size(61, 19);
            chkShowChart.TabIndex = 0;
            chkShowChart.Text = "0.3um";
            chkShowChart.CheckedChanged += ChkShowChart_CheckedChanged;
            // 
            // chkShow05
            // 
            chkShow05.AutoSize = true;
            chkShow05.Checked = true;
            chkShow05.CheckState = CheckState.Checked;
            chkShow05.Location = new Point(110, 22);
            chkShow05.Name = "chkShow05";
            chkShow05.Size = new Size(61, 19);
            chkShow05.TabIndex = 1;
            chkShow05.Text = "0.5um";
            chkShow05.CheckedChanged += ChkShowChart_CheckedChanged;
            // 
            // chkShow10
            // 
            chkShow10.AutoSize = true;
            chkShow10.Checked = true;
            chkShow10.CheckState = CheckState.Checked;
            chkShow10.Location = new Point(200, 22);
            chkShow10.Name = "chkShow10";
            chkShow10.Size = new Size(61, 19);
            chkShow10.TabIndex = 2;
            chkShow10.Text = "1.0um";
            chkShow10.CheckedChanged += ChkShowChart_CheckedChanged;
            // 
            // dgvData
            // 
            dgvData.AllowUserToAddRows = false;
            dgvData.AllowUserToDeleteRows = false;
            dgvData.Dock = DockStyle.Left;
            dgvData.Location = new Point(3, 163);
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(450, 469);
            dgvData.TabIndex = 2;
            // 
            // formsPlot1
            // 
            formsPlot1.Dock = DockStyle.Fill;
            formsPlot1.Location = new Point(453, 163);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(709, 469);
            formsPlot1.TabIndex = 3;
            formsPlot1.Load += formsPlot1_Load;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.Dock = DockStyle.Bottom;
            lblRecordCount.Location = new Point(453, 617);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Size = new Size(98, 15);
            lblRecordCount.TabIndex = 4;
            lblRecordCount.Text = "Total Records: 0";
            // 
            // QueryPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblRecordCount);
            Controls.Add(formsPlot1);
            Controls.Add(dgvData);
            Controls.Add(groupBoxSettings);
            Controls.Add(groupBoxQuery);
            Name = "QueryPage";
            Padding = new Padding(3);
            Size = new Size(1165, 635);
            groupBoxQuery.ResumeLayout(false);
            groupBoxQuery.PerformLayout();
            groupBoxSettings.ResumeLayout(false);
            groupBoxSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #region Component Designer generated code
        #endregion

        private System.Windows.Forms.GroupBox groupBoxQuery;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.ComboBox cmbStocker;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.Label lblStocker;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.GroupBox groupBoxSettings;
        private System.Windows.Forms.Label lblSpec10;
        private System.Windows.Forms.TextBox txtSpec10;
        private System.Windows.Forms.Label lblSpec05;
        private System.Windows.Forms.TextBox txtSpec05;
        private System.Windows.Forms.Label lblSpec03;
        private System.Windows.Forms.TextBox txtSpec03;
        private System.Windows.Forms.CheckBox chkShowSpec;
        private System.Windows.Forms.CheckBox chkShowChart;
        private System.Windows.Forms.CheckBox chkShow05;
        private System.Windows.Forms.CheckBox chkShow10;
        private System.Windows.Forms.DataGridView dgvData;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private System.Windows.Forms.Label lblRecordCount;
    }
}
