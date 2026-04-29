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
            lblSpecTitle = new Label();
            lblTrend = new Label();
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
            groupBoxQuery.BackColor = Color.WhiteSmoke;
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
            groupBoxQuery.Padding = new Padding(12, 8, 12, 8);
            groupBoxQuery.Size = new Size(1159, 68);
            groupBoxQuery.TabIndex = 0;
            groupBoxQuery.TabStop = false;
            groupBoxQuery.Text = "Query Settings";
            // 
            // dtpEndTime
            // 
            dtpEndTime.CustomFormat = "yyyy/MM/dd HH:mm:ss";
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.Location = new Point(573, 27);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.Size = new Size(170, 23);
            dtpEndTime.TabIndex = 6;
            // 
            // dtpStartTime
            // 
            dtpStartTime.CustomFormat = "yyyy/MM/dd HH:mm:ss";
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.Location = new Point(310, 27);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(170, 23);
            dtpStartTime.TabIndex = 5;
            // 
            // cmbStocker
            // 
            cmbStocker.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStocker.FormattingEnabled = true;
            cmbStocker.Location = new Point(80, 27);
            cmbStocker.Name = "cmbStocker";
            cmbStocker.Size = new Size(130, 23);
            cmbStocker.TabIndex = 4;
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Location = new Point(505, 31);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(63, 15);
            lblEndTime.TabIndex = 3;
            lblEndTime.Text = "End Time:";
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Location = new Point(230, 31);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(67, 15);
            lblStartTime.TabIndex = 2;
            lblStartTime.Text = "Start Time:";
            // 
            // lblStocker
            // 
            lblStocker.AutoSize = true;
            lblStocker.Location = new Point(20, 31);
            lblStocker.Name = "lblStocker";
            lblStocker.Size = new Size(52, 15);
            lblStocker.TabIndex = 1;
            lblStocker.Text = "Stocker:";
            // 
            // btnQuery
            // 
            btnQuery.BackColor = Color.FromArgb(37, 99, 235);
            btnQuery.FlatAppearance.BorderSize = 0;
            btnQuery.FlatStyle = FlatStyle.Flat;
            btnQuery.ForeColor = Color.White;
            btnQuery.Location = new Point(775, 26);
            btnQuery.Name = "btnQuery";
            btnQuery.Size = new Size(110, 28);
            btnQuery.TabIndex = 7;
            btnQuery.Text = "Query";
            btnQuery.UseVisualStyleBackColor = false;
            btnQuery.Click += BtnQuery_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(75, 85, 99);
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(900, 26);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(110, 28);
            btnExport.TabIndex = 8;
            btnExport.Text = "Export Excel";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += BtnExport_Click;
            // 
            // groupBoxSettings
            // 
            groupBoxSettings.BackColor = Color.White;
            groupBoxSettings.Controls.Add(lblSpecTitle);
            groupBoxSettings.Controls.Add(lblTrend);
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
            groupBoxSettings.Location = new Point(3, 71);
            groupBoxSettings.Name = "groupBoxSettings";
            groupBoxSettings.Padding = new Padding(12, 8, 12, 8);
            groupBoxSettings.Size = new Size(1159, 76);
            groupBoxSettings.TabIndex = 1;
            groupBoxSettings.TabStop = false;
            groupBoxSettings.Text = "Display Settings";
            // 
            // lblSpecTitle
            // 
            lblSpecTitle.AutoSize = true;
            lblSpecTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSpecTitle.Location = new Point(20, 51);
            lblSpecTitle.Name = "lblSpecTitle";
            lblSpecTitle.Size = new Size(34, 15);
            lblSpecTitle.TabIndex = 11;
            lblSpecTitle.Text = "SPEC";
            // 
            // lblTrend
            // 
            lblTrend.AutoSize = true;
            lblTrend.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTrend.Location = new Point(20, 24);
            lblTrend.Name = "lblTrend";
            lblTrend.Size = new Size(39, 15);
            lblTrend.TabIndex = 10;
            lblTrend.Text = "Trend";
            // 
            // lblSpec10
            // 
            lblSpec10.AutoSize = true;
            lblSpec10.Location = new Point(420, 51);
            lblSpec10.Name = "lblSpec10";
            lblSpec10.Size = new Size(77, 15);
            lblSpec10.TabIndex = 7;
            lblSpec10.Text = "1.0um SPEC:";
            // 
            // txtSpec10
            // 
            txtSpec10.Location = new Point(505, 47);
            txtSpec10.Name = "txtSpec10";
            txtSpec10.Size = new Size(80, 23);
            txtSpec10.TabIndex = 6;
            txtSpec10.Text = "1";
            txtSpec10.TextChanged += TxtSpec_TextChanged;
            // 
            // lblSpec05
            // 
            lblSpec05.AutoSize = true;
            lblSpec05.Location = new Point(250, 51);
            lblSpec05.Name = "lblSpec05";
            lblSpec05.Size = new Size(77, 15);
            lblSpec05.TabIndex = 5;
            lblSpec05.Text = "0.5um SPEC:";
            // 
            // txtSpec05
            // 
            txtSpec05.Location = new Point(335, 47);
            txtSpec05.Name = "txtSpec05";
            txtSpec05.Size = new Size(80, 23);
            txtSpec05.TabIndex = 4;
            txtSpec05.Text = "10";
            txtSpec05.TextChanged += TxtSpec_TextChanged;
            // 
            // lblSpec03
            // 
            lblSpec03.AutoSize = true;
            lblSpec03.Location = new Point(80, 51);
            lblSpec03.Name = "lblSpec03";
            lblSpec03.Size = new Size(77, 15);
            lblSpec03.TabIndex = 3;
            lblSpec03.Text = "0.3um SPEC:";
            // 
            // txtSpec03
            // 
            txtSpec03.Location = new Point(165, 47);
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
            chkShowChart.Location = new Point(80, 22);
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
            chkShow05.Location = new Point(150, 22);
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
            chkShow10.Location = new Point(220, 22);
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
            dgvData.AllowUserToResizeRows = false;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvData.BackgroundColor = Color.White;
            dgvData.BorderStyle = BorderStyle.None;
            dgvData.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvData.ColumnHeadersHeight = 32;
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvData.Dock = DockStyle.Left;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.GridColor = Color.FromArgb(229, 231, 235);
            dgvData.Location = new Point(3, 147);
            dgvData.MultiSelect = false;
            dgvData.Name = "dgvData";
            dgvData.ReadOnly = true;
            dgvData.RowHeadersVisible = false;
            dgvData.RowHeadersWidth = 51;
            dgvData.RowTemplate.Height = 28;
            dgvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvData.Size = new Size(430, 485);
            dgvData.TabIndex = 2;
            dgvData.DataBindingComplete += DgvData_DataBindingComplete;
            // 
            // formsPlot1
            // 
            formsPlot1.Dock = DockStyle.Fill;
            formsPlot1.Location = new Point(433, 147);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(729, 485);
            formsPlot1.TabIndex = 3;
            formsPlot1.Load += formsPlot1_Load;
            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.BackColor = Color.FromArgb(243, 244, 246);
            lblRecordCount.Dock = DockStyle.Bottom;
            lblRecordCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRecordCount.Location = new Point(433, 609);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.Padding = new Padding(8, 4, 8, 4);
            lblRecordCount.Size = new Size(111, 23);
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
        private System.Windows.Forms.Label lblSpecTitle;
        private System.Windows.Forms.Label lblTrend;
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
