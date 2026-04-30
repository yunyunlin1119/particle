using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using OfficeOpenXml;
using Particle.Helpers;
using ScottPlot;

namespace Particle.Forms
{
    public partial class QueryPage : UserControl
    {
        private const int XAxisTickCount = 6;
        private DataTable currentDataTable;
        private List<string> stockerList;

        public QueryPage()
        {
            InitializeComponent();

            try
            {
                // 只在 Designer 初始化完成後才嘗試初始化 Stocker 列表
                if (DesignMode)
                {
                    return; // 在設計時模式下跳過初始化
                }

                InitializeStockerList();
                SetupChart();
                // 設定預設時間範圍
                dtpStartTime.Value = DateTime.Now.AddHours(-1);
                dtpEndTime.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                Logger.Log($"Error in QueryPage constructor: {ex.Message}");
                // 不拋出異常，允許表單繼續載入
                try
                {
                    SetupChart();
                }
                catch { }
            }
        }

        private void InitializeStockerList()
        {
            try
            {
                stockerList = DatabaseHelper.GetStockerList();
                cmbStocker.Items.Add("All");
                cmbStocker.Items.AddRange(stockerList.ToArray());
                cmbStocker.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Logger.Log($"Error loading stocker list: {ex.Message}");
                cmbStocker.Items.Add("All");
                cmbStocker.SelectedIndex = 0;
            }
        }

        private void SetupChart()
        {
            formsPlot1.Plot.Clear();
            formsPlot1.Plot.Title("Particle Data Trend");
            formsPlot1.Plot.XLabel("Time");
            formsPlot1.Plot.YLabel("Count");
            ApplyQueryTimeAxis();
        }

        private void ApplyQueryTimeAxis()
        {
            (DateTime startTime, DateTime endTime) = GetQueryTimeRange();
            ApplyTimeAxis(startTime, endTime);
        }

        private void ApplyTimeAxis(DateTime startTime, DateTime endTime)
        {
            if (endTime <= startTime)
            {
                endTime = startTime.AddMinutes(1);
            }

            double[] tickPositions = new double[XAxisTickCount];
            string[] tickLabels = new string[XAxisTickCount];
            string labelFormat = GetTimeAxisLabelFormat(startTime, endTime);

            for (int i = 0; i < XAxisTickCount; i++)
            {
                double fraction = (double)i / (XAxisTickCount - 1);
                DateTime tickTime = startTime.AddTicks((long)((endTime - startTime).Ticks * fraction));
                tickPositions[i] = tickTime.ToOADate();
                tickLabels[i] = tickTime.ToString(labelFormat);
            }

            formsPlot1.Plot.Axes.Bottom.SetTicks(tickPositions, tickLabels);
            formsPlot1.Plot.Axes.SetLimitsX(startTime.ToOADate(), endTime.ToOADate());
        }

        private (DateTime StartTime, DateTime EndTime) GetQueryTimeRange()
        {
            DateTime startTime = dtpStartTime.Value;
            DateTime endTime = dtpEndTime.Value;

            if (endTime <= startTime)
            {
                endTime = startTime.AddMinutes(1);
            }

            return (startTime, endTime);
        }

        private static string GetTimeAxisLabelFormat(DateTime startTime, DateTime endTime)
        {
            TimeSpan range = endTime - startTime;

            if (range.TotalDays >= 1)
                return "MM/dd HH:mm";

            if (range.TotalMinutes >= 1)
                return "HH:mm";

            return "HH:mm:ss";
        }

        private async void BtnQuery_Click(object sender, EventArgs e)
        {
            try
            {
                btnQuery.Enabled = false;
                btnQuery.Text = "Querying...";

                string stkName = cmbStocker.SelectedItem?.ToString() == "All" ? "" : cmbStocker.SelectedItem?.ToString() ?? "";
                DateTime startTime = dtpStartTime.Value;
                DateTime endTime = dtpEndTime.Value;

                // 非同步查詢資料庫
                currentDataTable = await System.Threading.Tasks.Task.Run(() =>
                    DatabaseHelper.QueryParticleData(stkName, startTime, endTime));

                // 綁定到 DataGridView
                dgvData.DataSource = currentDataTable;
                // 假設你的 DataGridView 名稱為 dataGridView1，且 m_time 是第 1 欄 (索引從 0 開始)
                dgvData.Columns["m_time"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
                ApplyGridSpecHighlight();

                // 更新記錄計數
                lblRecordCount.Text = $"Total Records: {currentDataTable.Rows.Count}";

                // 更新圖表
                UpdateChart();
            }
            catch (Exception ex)
            {
                Logger.Log($"Query error: {ex.Message}");
                MessageBox.Show($"Query failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnQuery.Enabled = true;
                btnQuery.Text = "Query";
            }
        }

        private void UpdateChart()
        {
            if (currentDataTable == null || currentDataTable.Rows.Count == 0)
            {
                SetupChart();
                formsPlot1.Refresh();
                return;
            }

            formsPlot1.Plot.Clear();

            // 準備時間和數值數據
              var times = new List<DateTime>();
            //var times  = new List<string>();
            var values03 = new List<double>();
            var values05 = new List<double>();
            var values10 = new List<double>();

            foreach (DataRow row in currentDataTable.Rows)
            {
                if (row["m_time"] != DBNull.Value &&
                    row["pd_03"] != DBNull.Value &&
                    row["pd_05"] != DBNull.Value &&
                    row["pd_10"] != DBNull.Value)
                {
                    times.Add(Convert.ToDateTime(row["m_time"]));
                    values03.Add(Convert.ToDouble(row["pd_03"]));
                    values05.Add(Convert.ToDouble(row["pd_05"]));
                    values10.Add(Convert.ToDouble(row["pd_10"]));
                }
            }

            if (times.Count > 0)
            {
                // 轉換為 OLE Automation Date 格式（ScottPlot 需要）
                var orderedData = times
                    .Select((time, index) => new
                    {
                        Time = time,
                        Value03 = values03[index],
                        Value05 = values05[index],
                        Value10 = values10[index]
                    })
                    .OrderBy(x => x.Time)
                    .ToList();

                var xData = orderedData.Select(x => x.Time.ToOADate()).ToArray();
                var y03 = orderedData.Select(x => x.Value03).ToArray();
                var y05 = orderedData.Select(x => x.Value05).ToArray();
                var y10 = orderedData.Select(x => x.Value10).ToArray();

                // 繪製資料線
                if (chkShowChart.Checked)
                {
                    var scatter03 = formsPlot1.Plot.Add.Scatter(xData, y03);
                    scatter03.LegendText = "0.3μm";
                    scatter03.Color = Colors.Blue;
                }

                if (chkShow05.Checked)
                {
                    var scatter05 = formsPlot1.Plot.Add.Scatter(xData, y05);
                    scatter05.LegendText = "0.5μm";
                    scatter05.Color = Colors.Green;
                }

                if (chkShow10.Checked)
                {
                    var scatter10 = formsPlot1.Plot.Add.Scatter(xData, y10);
                    scatter10.LegendText = "1.0μm";
                    scatter10.Color = Colors.Red;
                }

                // 設定 X 軸為日期時間格式
                var ax = formsPlot1.Plot.Axes.Bottom;
                ax.Label.Text = "Time";

                // 添加 SPEC 線
                if (chkShowSpec.Checked)
                {
                    AddSpecLines();
                }

                formsPlot1.Plot.Axes.AutoScaleY();
                ApplyTimeAxis(orderedData.First().Time, orderedData.Last().Time);

                formsPlot1.Plot.Title("Particle Data Trend");
                formsPlot1.Plot.XLabel("Time");
                formsPlot1.Plot.YLabel("Count");
                formsPlot1.Plot.Legend.IsVisible = chkShowChart.Checked || chkShow05.Checked || chkShow10.Checked || chkShowSpec.Checked;
            }

            formsPlot1.Refresh();
        }

        private void AddSpecLines()
        {
            // 讀取 SPEC 值
            if (chkShowChart.Checked && double.TryParse(txtSpec03.Text, out double spec03))
            {
                var line03 = formsPlot1.Plot.Add.HorizontalLine(spec03);
                line03.LegendText = "SPEC 0.3μm";
                line03.Color = Colors.Blue;
                line03.LineWidth = 2;
                line03.LinePattern = LinePattern.Dashed;
            }

            if (chkShow05.Checked && double.TryParse(txtSpec05.Text, out double spec05))
            {
                var line05 = formsPlot1.Plot.Add.HorizontalLine(spec05);
                line05.LegendText = "SPEC 0.5μm";
                line05.Color = Colors.Green;
                line05.LineWidth = 2;
                line05.LinePattern = LinePattern.Dashed;
            }

            if (chkShow10.Checked && double.TryParse(txtSpec10.Text, out double spec10))
            {
                var line10 = formsPlot1.Plot.Add.HorizontalLine(spec10);
                line10.LegendText = "SPEC 1.0μm";
                line10.Color = Colors.Red;
                line10.LineWidth = 2;
                line10.LinePattern = LinePattern.Dashed;
            }
        }

        private void TxtSpec_TextChanged(object sender, EventArgs e)
        {
            ApplyGridSpecHighlight();

            // 當 SPEC 值改變時，更新圖表
            if (currentDataTable?.Rows.Count > 0 && chkShowSpec.Checked)
            {
                UpdateChart();
            }
        }

        private void ApplyGridSpecHighlight()
        {
            if (dgvData.Rows.Count == 0)
            {
                return;
            }

            double? spec03 = TryGetSpecValue(txtSpec03.Text);
            double? spec05 = TryGetSpecValue(txtSpec05.Text);
            double? spec10 = TryGetSpecValue(txtSpec10.Text);

            foreach (DataGridViewRow row in dgvData.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                ApplySpecHighlight(row, "pd_03", spec03);
                ApplySpecHighlight(row, "pd_05", spec05);
                ApplySpecHighlight(row, "pd_10", spec10);
            }
        }

        private static double? TryGetSpecValue(string text)
        {
            return double.TryParse(text, out double value) ? value : null;
        }

        private void ApplySpecHighlight(DataGridViewRow row, string columnName, double? specValue)
        {
            if (!dgvData.Columns.Contains(columnName))
            {
                return;
            }

            DataGridViewCell cell = row.Cells[columnName];
            cell.Style.BackColor = System.Drawing.Color.White;
            cell.Style.ForeColor = System.Drawing.Color.FromArgb(17, 24, 39);
            cell.Style.SelectionBackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            cell.Style.SelectionForeColor = System.Drawing.Color.White;
            cell.ToolTipText = string.Empty;

            if (!specValue.HasValue || cell.Value == null || cell.Value == DBNull.Value)
            {
                return;
            }

            if (double.TryParse(cell.Value.ToString(), out double cellValue) && cellValue > specValue.Value)
            {
                cell.Style.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
                cell.Style.ForeColor = System.Drawing.Color.FromArgb(153, 27, 27);
                cell.Style.SelectionBackColor = System.Drawing.Color.FromArgb(220, 38, 38);
                cell.Style.SelectionForeColor = System.Drawing.Color.White;
                cell.ToolTipText = $"Value {cellValue} exceeds SPEC {specValue.Value}";
            }
        }

        private void DgvData_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            ApplyGridSpecHighlight();
        }

        private void ChkShowChart_CheckedChanged(object sender, EventArgs e)
        {
            if (currentDataTable?.Rows.Count > 0)
            {
                UpdateChart();
            }
            else
            {
                SetupChart();
                formsPlot1.Refresh();
            }
        }

        private void ChkShowSpec_CheckedChanged(object sender, EventArgs e)
        {
            if (currentDataTable?.Rows.Count > 0)
            {
                UpdateChart();
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentDataTable?.Rows.Count == 0)
                {
                    MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook (*.xlsx)|*.xlsx";
                    sfd.FileName = $"ParticleData_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        ExportToExcel(sfd.FileName);
                        MessageBox.Show($"Data exported successfully to:\n{sfd.FileName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Export error: {ex.Message}");
                MessageBox.Show($"Export failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel(string filePath)
        {
            // EPPlus 免費版本需要設定授權上下文
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            using (var package = new OfficeOpenXml.ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Particle Data");

                // 添加欄位標題
                int colIndex = 1;
                foreach (DataColumn column in currentDataTable.Columns)
                {
                    worksheet.Cells[1, colIndex].Value = column.ColumnName;
                    colIndex++;
                }

                // 添加資料
                int rowIndex = 2;
                foreach (DataRow row in currentDataTable.Rows)
                {
                    colIndex = 1;
                    foreach (DataColumn column in currentDataTable.Columns)
                    {
                        worksheet.Cells[rowIndex, colIndex].Value = row[column];
                        colIndex++;
                    }
                    rowIndex++;
                }

                // 自動調整列寬
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // 保存檔案
                package.SaveAs(new FileInfo(filePath));
            }
        }

        private void formsPlot1_Load(object sender, EventArgs e)
        {

        }
    }
}
