using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader; // 必須補上這行
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic.Logging;
using Particle.Helpers;
using Particle.Models;
using ScottPlot;
using ScottPlot.MultiplotLayouts;
using ScottPlot.WinForms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
namespace Particle.Forms
{
    /// <summary>
    /// 主表單 - 粒子監測客戶端
    /// 對應 VB6 的 frmClient.frm
    /// </summary>
    public partial class MainForm : Form
    {
        // TCP Client
        private TcpClient? tcpClient;
        private NetworkStream? networkStream;
        private readonly object tcpClientLock = new object();

        // 表單變數（對應 VB6 Public 變數）
        private int icount = 0;
        private string rstr = "";
        private int k = 0;
        private int cnt_03 = 0, cnt_05 = 0, cnt_01 = 0;
        private int nmb = 0;
        private string strData = "";
        private string pd_log = "";
        private string pd_ini = "";
        private string pd_csv = "";
        private string alarm_csv = "";
        private int tx03_spc = 0, tx05_spc = 0, tx10_spc = 0;
        private int intloop = 0;
        private int tm_ck = 0;
        private string Monitor_time = "";        // 命令資料
        private byte[] wbyte = Array.Empty<byte>();
        private DateTime lastActionTime;
        Stopwatch watch = new Stopwatch();

        //private byte[] rbyte;

        // 圖表數據（用於繪製）
        //private List<int> chart03Data = new List<int>();
        //private List<int> chart05Data = new List<int>();
        //private List<int> chart10Data = new List<int>();
        //private const int MaxChartPoints = 70;

        // --- 1. 這裡就是「類別層級」宣告，變數要放在這裡 ---
        // 這樣所有的 Method (InitChart, UpdateChart) 才能都看得到它們
        List<DateTime> timeData = new List<DateTime>();
        List<double> chart03Data = new List<double>();
        List<double> chart05Data = new List<double>();
        List<double> chart10Data = new List<double>();

        private readonly Dictionary<Control, Rectangle> monitorOriginalBounds = new Dictionary<Control, Rectangle>();
        private Size monitorOriginalClientSize = Size.Empty;
        private bool monitorScalingInitialized = false;


        //// Windows Authentication（推薦）
        //private static readonly string ConnectionString = 
        //    @"Server=localhost;Database=Particle_DB;Integrated Security=true;";

        // SQL Server Authentication
        //private static readonly string ConnectionString =
        //    @"Server=localhost;Database=Particle_DB;User Id=sa;Password=ada0429!;";


        public MainForm()
        {
            InitializeComponent();

            InitChart(); // 呼叫初始化
        }

        private void InitChart()
        {
            // 這裡可以使用 timeData，因為它宣告在上面

            //formsPlot1.Plot.Axes.DateTimeTicks(ScottPlot.Edge.Bottom);
            // 強制指定底部的 tick 產生器為時間格式
            formsPlot1.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.DateTimeAutomatic();
            formsPlot1.Plot.Title("Particle Monitor");
        }
        private void RefreshPlot()
        {
            // 1. 清除舊的繪圖物件
            formsPlot1.Plot.Clear();

            if (timeData.Count < 2) return;

            // 2. 轉換資料格式 (X 軸必須是 double 陣列，儲存的是 DateTime 的 OADate)
            double[] xs = timeData.Select(x => x.ToOADate()).ToArray();
            double[] ys03 = chart03Data.ToArray();
            double[] ys05 = chart05Data.ToArray();
            double[] ys10 = chart10Data.ToArray();

            // 3. 加入數據線 (ScottPlot 5 使用 Add.Scatter)
            var s1 = formsPlot1.Plot.Add.Scatter(xs, ys03);
            s1.LegendText = "0.3um";
            s1.Color = ScottPlot.Colors.Red;

            var s2 = formsPlot1.Plot.Add.Scatter(xs, ys05);
            s2.LegendText = "0.5um";
            s2.Color = ScottPlot.Colors.Green;

            var s3 = formsPlot1.Plot.Add.Scatter(xs, ys10);
            s3.LegendText = "1.0um";
            s3.Color = ScottPlot.Colors.Blue;

            // 4. 設定 X 軸為時間顯示 (這是你報錯的地方)
            //formsPlot1.Plot.Axes.DateTimeTicks(ScottPlot.Edge.Bottom);
            // 強制指定底部的 tick 產生器為時間格式
            formsPlot1.Plot.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.DateTimeAutomatic();

            // 5. 自動調整縮放並重新整理介面
            formsPlot1.Plot.Axes.AutoScale();
            formsPlot1.Refresh();
        }
        /// <summary>
        /// 表單加載事件（對應 Form_Load）
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // 保存原始字體
                //           Font originalFont = groupBoxMonitor.Font;

                // 改變 GroupBox 字體大小（只影響標題）
                //          groupBoxMonitor.Font = new Font("Microsoft Sans Serif", 12, System.Drawing.FontStyle.Regular);

                // 恢復所有子控件的原始字體
                //foreach (Control control in groupBoxMonitor.Controls)
                //{
                //    control.Font = originalFont;
                //}


                // 初始化配置檔案路徑
                string appPath = Application.StartupPath;
                pd_log = System.IO.Path.Combine(appPath, "particle.log");
                pd_ini = System.IO.Path.Combine(appPath, "PD.ini");
                //Logger.WriteParticleLog($"{(comboStockerName?.Text ?? "N/A")},{DateTime.Now:yyyy/MM/dd HH:mm:ss},{cnt_03},{cnt_05},{cnt_01}", GlobalData.logPath);
                //Logger.WriteParticleLog($"{(string.IsNullOrEmpty(comboStockerName?.Text) ? "N/A" : comboStockerName.Text)},{DateTime.Now:yyyy/MM/dd HH:mm:ss},{cnt_03},{cnt_05},{cnt_01}", GlobalData.logPath);
                timer4.Start();




                // 從 INI 檔案讀取 Alarm 路徑（設定預設值以避免為 null）
                alarm_csv = ConfigHelper.GetValue(pd_ini, "common", "Alarm_File_Path", "");
                GlobalData.SERVERNAME = ConfigHelper.GetValue(pd_ini, "common", "SERVERNAME", "localhost");
                GlobalData.Monitor_Time = ConfigHelper.GetValue(pd_ini, "common", "Monitor_Time", "1");
                GlobalData.DATABASENAME = ConfigHelper.GetValue(pd_ini, "common", "DATABASENAME", "Particle_DB");
                GlobalData.LOGINNAME = ConfigHelper.GetValue(pd_ini, "common", "LOGINNAME", "sa");
                GlobalData.PASSWORD = ConfigHelper.GetValue(pd_ini, "common", "PASSWORD", "");
                GlobalData.DB_Write = ConfigHelper.GetValue(pd_ini, "common", "DB_Write", "0");
                GlobalData.STK1 = ConfigHelper.GetValue(pd_ini, "common", "STK1_IP", "127.0.0.1");
                GlobalData.STK2 = ConfigHelper.GetValue(pd_ini, "common", "STK2_IP", "127.0.0.1");
                GlobalData.STK3 = ConfigHelper.GetValue(pd_ini, "common", "STK3_IP", "127.0.0.1");
                GlobalData.STK4 = ConfigHelper.GetValue(pd_ini, "common", "STK4_IP", "127.0.0.1");

                // 安全地解析 Monitor_Time，設定預設值
                int monitorTimeValue = 1;
                if (!string.IsNullOrWhiteSpace(GlobalData.Monitor_Time) && int.TryParse(GlobalData.Monitor_Time, out int parsedValue) && parsedValue > 0)
                {
                    monitorTimeValue = parsedValue;
                }
                Monitor_time = (monitorTimeValue * 1000).ToString();
                txtTimerInterval.Text = monitorTimeValue.ToString();

                //statusIndicator03.Status = (cnt_03 >= tx03_spc) ? LightStatus.Alarm : LightStatus.Warn;
                //statusIndicator05.Status = (cnt_05 >= tx05_spc) ? LightStatus.Connected : LightStatus.Warn;
                //statusIndicator10.Status = (cnt_01 >= tx10_spc) ? LightStatus.Warn : LightStatus.Warn;


                // 初始化 Combo 列表
                comboStockerName.Items.Clear();
                comboStockerName.Items.AddRange(new[]
                {
                    "SA03", "SA04", "SA05", "SA06"
                });
                comboStockerName.SelectedIndex = 0;

                // 初始化計數
                icount = 0;
                cnt_03 = 0;
                cnt_05 = 0;
                cnt_01 = 0;
                k = 0;

                // 讀取規格（設定預設值）
                tx03_spc = int.TryParse(txt03Spec.Text, out int spec03) && spec03 > 0 ? spec03 : 30;
                tx05_spc = int.TryParse(txt05Spec.Text, out int spec05) && spec05 > 0 ? spec05 : 10;
                tx10_spc = int.TryParse(txt10Spec.Text, out int spec10) && spec10 > 0 ? spec10 : 1;

                // 初始化命令
                string cmd = "AA550AFF5100F0F0F0000000FF00\r\n";
                wbyte = System.Text.Encoding.ASCII.GetBytes(cmd);

                // 禁用按鈕（未連接）
                btnTimerToggle.Enabled = false;
                btnSend.Enabled = false;
                btnTimerToggle.Enabled = false;

                // 設定計時器間隔（確保有效值）
                int timerInterval = monitorTimeValue > 0 ? monitorTimeValue * 1000 : 1000;
                timer2.Interval = timerInterval;
                timer3.Interval = timerInterval;

                //設定連線時間初始值
                lastActionTime = DateTime.Now;
                // 設定 PictureBox 繪圖事件
                //pictureBoxChart.Paint += new PaintEventHandler(PictureBoxChart_Paint);
                watch.Start();
                // 測試資料庫連接
                // 寫入資料庫(DB_Write---1:寫入、0:不寫入)
                if (GlobalData.DB_Write == "1")
                {
                    if (DatabaseHelper.TestConnection())
                    {
                        Logger.Log("Database connection successful");
                    }
                    else
                    {
                        MessageBox.Show("Database connection failed. Check connection string.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                // 如果 PD.ini 檔案不存在，顯示警告
                if (!System.IO.File.Exists(pd_ini))
                {
                    Logger.Log("PD.ini file not found. Using default configuration.");
                    MessageBox.Show("PD.ini file not found. Using default configuration values.", "Configuration Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Logger.Log("Application started");
                InitializeMonitorScaling();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during initialization: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Log($"MainForm_Load error: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void InitializeMonitorScaling()
        {
            if (monitorScalingInitialized)
            {
                return;
            }

            monitorOriginalClientSize = tabPage1.ClientSize;
            CaptureMonitorControlLayout(tabPage1);
            tabPage1.Resize += TabPage1_Resize;
            monitorScalingInitialized = true;
        }

        private void CaptureMonitorControlLayout(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                monitorOriginalBounds[control] = control.Bounds;

                if (control.Controls.Count > 0)
                {
                    CaptureMonitorControlLayout(control);
                }
            }
        }

        private void TabPage1_Resize(object sender, EventArgs e)
        {
            ApplyMonitorScaling();
        }

        private void ApplyMonitorScaling()
        {
            if (!monitorScalingInitialized || monitorOriginalClientSize.Width <= 0 || monitorOriginalClientSize.Height <= 0)
            {
                return;
            }

            float scaleX = (float)tabPage1.ClientSize.Width / monitorOriginalClientSize.Width;
            float scaleY = (float)tabPage1.ClientSize.Height / monitorOriginalClientSize.Height;

            tabPage1.SuspendLayout();
            try
            {
                ScaleMonitorChildren(tabPage1, scaleX, scaleY);
            }
            finally
            {
                tabPage1.ResumeLayout();
            }

            formsPlot1.Refresh();
        }

        private void ScaleMonitorChildren(Control parent, float scaleX, float scaleY)
        {
            foreach (Control control in parent.Controls)
            {
                if (monitorOriginalBounds.TryGetValue(control, out Rectangle bounds))
                {
                    control.Bounds = new Rectangle(
                        (int)Math.Round(bounds.X * scaleX),
                        (int)Math.Round(bounds.Y * scaleY),
                        Math.Max(1, (int)Math.Round(bounds.Width * scaleX)),
                        Math.Max(1, (int)Math.Round(bounds.Height * scaleY)));
                }

                if (control.Controls.Count > 0)
                {
                    ScaleMonitorChildren(control, scaleX, scaleY);
                }
            }
        }

        /// <summary>
        /// 表單關閉事件（對應 Form_QueryUnload）
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }

        }

        /// <summary>
        /// Combo 選擇變化事件（對應 Combo1_Click）
        /// </summary>
        private void ComboStockerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lblClientStatus.Text != "Connected." && comboStockerName.SelectedItem != null)
            {
                //string selected = comboStockerName.SelectedItem.ToString();
                // 如果 SelectedItem 是 null，ToString() 就不會執行，並回傳 null，最後轉為 ""
                string selected = comboStockerName.SelectedItem?.ToString() ?? string.Empty;
                string ip = selected switch
                {
                    "SA03" => GlobalData.STK1,
                    "SA04" => GlobalData.STK2,
                    "SA05" => GlobalData.STK3,
                    "SA06" => GlobalData.STK4,
                    _ => ""
                };

                if (!string.IsNullOrEmpty(ip))
                {
                    txtClientIP.Text = ip;
                }

                // 更新 Alarm CSV 路徑
                if (!string.IsNullOrEmpty(selected))
                {
                    string basePath = ConfigHelper.GetValue(pd_ini, "common", "Alarm_File_Path", "");
                    alarm_csv = basePath.Substring(0, Math.Min(26, basePath.Length)) + "_" + selected + ".csv";
                }
            }
            else if (lblClientStatus.Text == "Connected.")
            {
                MessageBox.Show("Cannot change stocker while connected! Please disconnect first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboStockerName.Enabled = false;
            }
        }

        /// <summary>
        /// 連接按鈕事件（對應 cmdConnect_Click）
        /// </summary>
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                timer1.Start();


                btnTimerToggle.Enabled = true;
                //btnTimerToggle.Enabled = true;
                //btnSend.Enabled = true;

                // 重置計數
                k = 0;
                icount = 0;
                cnt_03 = 0;
                cnt_05 = 0;
                cnt_01 = 0;
                tm_ck = 0;

                // 清空圖表數據
                chart03Data.Clear();
                chart05Data.Clear();
                chart10Data.Clear();

                // 讀取規格
                tx03_spc = int.TryParse(txt03Spec.Text, out int spec03) ? spec03 : 30;
                tx05_spc = int.TryParse(txt05Spec.Text, out int spec05) ? spec05 : 10;
                tx10_spc = int.TryParse(txt10Spec.Text, out int spec10) ? spec10 : 1;

                // 設定計時器
                if (int.TryParse(Monitor_time, out int interval))
                {
                    timer3.Interval = interval;
                }

                // 清空訊息
                txtMessage.Text = "";

                // 設定連線參數
                string host = txtClientIP.Text ?? "127.0.0.1";
                if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
                    host = "127.0.0.1";

                int port = int.TryParse(txtClientIP.Text, out int p) ? p : 2323;

                // 檢查是否已連接
                if (tcpClient == null || !tcpClient.Connected)
                {
                    tcpClient = new TcpClient();

                    //tcpClient.ReceiveTimeout = 5000; // 設定 5 秒沒收到資料就噴 Exception
                    //tcpClient.SendTimeout = 5000;    // 設定 5 秒送不出去就噴 Exception

                    tcpClient.BeginConnect(host, port, new AsyncCallback(OnConnectComplete), null);
                    lblClientStatus.Text = "Connecting...";
                    statusIndicator_Connect.Status = LightStatus.Connecting;
                    lastActionTime = DateTime.Now;


                }
                else
                {
                    MessageBox.Show("Client is already connected!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                btnConnect.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Log($"BtnConnect_Click error: {ex.Message}");
            }
        }

        /// <summary>
        /// 連接完成回調
        /// </summary>
        private void OnConnectComplete(IAsyncResult ar)
        {
            try
            {
                lock (tcpClientLock)
                {
                    if (tcpClient == null || tcpClient.Connected == false)
                    {
                        Logger.Log("Connection callback received but tcpClient was disposed");

                        ////lblClientStatus.Text = "Not Connected";

                        ////// 確保狀態燈與控制項名稱正確
                        ////statusIndicator_Connect.Status = LightStatus.Disconnected;

                        ////btnConnect.Enabled = true;
                        ////btnSend.Enabled = false;
                        ////btnTimerToggle.Enabled = false;

                        ////// 斷線後允許使用者重新選擇設備
                        ////comboStockerName.Enabled = true;

                        ////// 停止自動計時器
                        ////timer1.Enabled = false;
                        return;
                    }

                    tcpClient.EndConnect(ar);
                    networkStream = tcpClient.GetStream();

                    // 開始接收數據
                    byte[] buffer = new byte[1024];
                    networkStream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(OnDataReceived), buffer);

                    this.Invoke(new Action(() =>
                    {
                        lblClientStatus.Text = "Connected.";
                        statusIndicator_Connect.Status = LightStatus.Connected;
                        comboStockerName.Enabled = false;
                        btnSend.Enabled = true;
                        timer2.Start();
                    }));

                    Logger.Log("Connected to server");
                }
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    Logger.Log($"Connection failed: {ex.Message}", "Error");
                    lblClientStatus.Text = "Not Connected";
                    statusIndicator_Connect.Status = LightStatus.Disconnected;
                    btnConnect.Enabled = true;
                    //20260429 ck add
                    btnSend.Enabled = false;
                    btnTimerToggle.Enabled = false;

                    // 斷線後允許使用者重新選擇設備
                    comboStockerName.Enabled = true;




                }));
                Logger.Log($"OnConnectComplete error: {ex.Message}");
            }
        }

        /// <summary>
        /// 數據接收回調
        /// </summary>
        private void OnDataReceived(IAsyncResult ar)
        {
            try
            {
                //int bytesRead = networkStream.EndRead(ar);
                //if (bytesRead > 0)
                //{
                //    byte[] buffer = (byte[])ar.AsyncState;
                //    string receivedData = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);

                //    this.Invoke(new Action(() =>
                //    {
                //        ProcessReceivedData(receivedData);
                //    }));

                //    // 繼續接收
                //    networkStream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(OnDataReceived), buffer);
                //}
                // 1. 安全地取出 Buffer 物件
                if (ar.AsyncState is not byte[] buffer) return;

                // 2. 檢查網路串流是否還活著
                if (networkStream == null || !networkStream.CanRead) return;

                int bytesRead = networkStream.EndRead(ar);

                if (bytesRead > 0)
                {
                    // 3. 根據編譯器建議，確保參數安全性
                    // 使用 ASCII 或是 UTF8 (視你的設備通訊協定而定)
                    string receivedData = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    // 4. 使用執行緒安全的方式更新 UI
                    this.Invoke(new Action(() =>
                    {
                        // 確保處理邏輯不會因為 UI 元件 null 而崩潰
                        ProcessReceivedData(receivedData);
                    }));

                    // 5. 繼續接收：確保再次傳入 buffer 作為 AsyncState
                    networkStream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(OnDataReceived), buffer);
                }

            }
            catch (Exception ex)
            {
                Logger.Log($"OnDataReceived error: {ex.Message}");
            }
        }

        /// <summary>
        /// 處理接收的數據（對應 WskClient_DataArrival）
        /// </summary>
        private void ProcessReceivedData(string data)
        {
            try
            {
                if (data.Length <= 10)


                {
                    DisconnectClient();
                    //BtnConnect_Click(null, null);
                    BtnConnect_Click(this, EventArgs.Empty);
                    return;
                }

                if (data.Length > 95)
                {
                    txtMessage.Text = data;
                    lblClientStatus.Text = "Connected.";
                    statusIndicator_Connect.Status = LightStatus.Connected;

                    // 解析數據
                    try
                    {
                        cnt_03 = int.Parse(data.Substring(38, 8), System.Globalization.NumberStyles.HexNumber);
                        txt03Value.Text = cnt_03.ToString();
                        //SetIndicatorColor(indicator03, cnt_03 > tx03_spc ? System.Drawing.Color.Red : System.Drawing.Color.Green);
                        // SetIndicatorColor(statusIndicator03, cnt_03 > tx03_spc ? System.Drawing.Color.Red : System.Drawing.Color.Green);
                        statusIndicator03.Status = (cnt_03 > tx03_spc) ? LightStatus.Alarm : LightStatus.Connected;

                        cnt_05 = int.Parse(data.Substring(46, 8), System.Globalization.NumberStyles.HexNumber);
                        txt05Value.Text = cnt_05.ToString();
                        //SetIndicatorColor(indicator05, cnt_05 > tx05_spc ? System.Drawing.Color.Red : System.Drawing.Color.Green);
                        statusIndicator05.Status = (cnt_05 > tx05_spc) ? LightStatus.Alarm : LightStatus.Connected;

                        cnt_01 = int.Parse(data.Substring(54, 8), System.Globalization.NumberStyles.HexNumber);
                        txt10Value.Text = cnt_01.ToString();
                        //SetIndicatorColor(indicator10, cnt_01 > tx10_spc ? System.Drawing.Color.Red : System.Drawing.Color.Green);
                        statusIndicator10.Status = (cnt_01 > tx10_spc) ? LightStatus.Alarm : LightStatus.Connected;

                        // 記錄數據到 CSV
                        string timestamp = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        string csvData = $"{timestamp},{cnt_03},{cnt_05},{cnt_01}";

                        pd_csv = System.IO.Path.Combine(Application.StartupPath, $"PD_{DateTime.Now:yyyyMMdd}.csv");
                        Logger.Log(csvData, pd_csv);


                        string selected = comboStockerName?.SelectedItem?.ToString() ?? "";
                        if (!string.IsNullOrEmpty(selected))
                        {
                            pd_csv = System.IO.Path.Combine(Application.StartupPath, $"PD_{DateTime.Now:yyyyMMdd}_{selected}.csv");
                            Logger.Log(csvData, pd_csv);
                        }

                        // 警告機制
                        if (cnt_03 >= 35 && !System.IO.File.Exists(alarm_csv))
                        {
                            Logger.Log(csvData, alarm_csv);
                        }
                        else if (cnt_03 < 35 && System.IO.File.Exists(alarm_csv))
                        {
                            FileOperationHelper.DeleteFile(alarm_csv, true);
                        }

                        // 寫入資料庫(DB_Write---1:寫入、0:不寫入)
                        if (GlobalData.DB_Write == "1")
                        {
                            bool dbResult = DatabaseHelper.InsertParticleData(
                                selected,
                                DateTime.Now,
                                cnt_03,
                                cnt_05,
                                cnt_01
                            );


                            if (dbResult)
                            {
                                Logger.Log($"Data written to database: {selected},{DateTime.Now:yyyy/MM/dd HH:mm:ss},{cnt_03},{cnt_05},{cnt_01}");

                                // Logger.WriteParticleLog($"{comboStockerName.Text},{DateTime.Now},{cnt_03},{cnt_05},{cnt_01}", GlobalData.logPath);
                                //Logger.WriteParticleLog($"{(comboStockerName?.Text ?? "N/A")},{DateTime.Now:yyyy/MM/dd HH:mm:ss},{cnt_03},{cnt_05},{cnt_01}", GlobalData.logPath);
                                Logger.WriteParticleLog($"{(string.IsNullOrEmpty(comboStockerName?.Text) ? "N/A" : comboStockerName.Text)},{DateTime.Now:yyyy/MM/dd HH:mm:ss},{cnt_03},{cnt_05},{cnt_01}", GlobalData.logPath);
                            }

                            else
                            {
                                Logger.Log("Failed to write data to database");
                            }
                        }

                        // 更新圖表數據
                        //if (chart03Data.Count >= MaxChartPoints)
                        //{
                        //    chart03Data.RemoveAt(0);
                        //    chart05Data.RemoveAt(0);
                        //    chart10Data.RemoveAt(0);
                        //}

                        //chart03Data.Add(cnt_03);
                        //chart05Data.Add(cnt_05);
                        //chart10Data.Add(cnt_01);

                        // 重繪圖表
                        // pictureBoxChart.Invalidate();
                        // 初始化圖表
                        // --- 2. 在這裡使用時就不會報錯了 ---
                        DateTime now = DateTime.Now;

                        timeData.Add(now);
                        chart03Data.Add(cnt_03);
                        chart05Data.Add(cnt_05);
                        chart10Data.Add(cnt_01);

                        // 更新圖表
                        RefreshPlot();






                        k++;
                    }
                    catch (Exception ex)
                    {
                        Logger.Log($"Data parsing error: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"ProcessReceivedData error: {ex.Message}");
            }
        }

        /// <summary>
        /// 圖表繪製事件
        /// </summary>
        //private void PictureBoxChart_Paint(object sender, PaintEventArgs e)
        //{
        //    try
        //    {
        //        e.Graphics.Clear(Color.White);

        //        if (chart03Data.Count == 0)
        //            return;

        //        int width = pictureBoxChart.Width;
        //        int height = pictureBoxChart.Height;
        //        int margin = 50;
        //        int chartWidth = width - 2 * margin;
        //        int chartHeight = height - 2 * margin;

        //        // 繪製坐標軸
        //        e.Graphics.DrawLine(Pens.Black, margin, height - margin, width - margin, height - margin); // X軸
        //        e.Graphics.DrawLine(Pens.Black, margin, margin, margin, height - margin); // Y軸

        //        if (chart03Data.Count < 2)
        //            return;

        //        // 計算最大值
        //        int maxValue = Math.Max(
        //            Math.Max(chart03Data.Max(), chart05Data.Max()),
        //            chart10Data.Max()
        //        );
        //        maxValue = Math.Max(maxValue, 100); // 最少 100

        //        // 計算點之間的距離
        //        float pointDistance = (float)chartWidth / (chart03Data.Count - 1);

        //        // 繪製 0.3um 數據線（紅色）
        //        for (int i = 0; i < chart03Data.Count - 1; i++)
        //        {
        //            float x1 = margin + i * pointDistance;
        //            float y1 = height - margin - (float)(chart03Data[i] * chartHeight / maxValue);
        //            float x2 = margin + (i + 1) * pointDistance;
        //            float y2 = height - margin - (float)(chart03Data[i + 1] * chartHeight / maxValue);
        //            e.Graphics.DrawLine(new Pen(Color.Red, 2), x1, y1, x2, y2);
        //        }

        //        // 繪製 0.5um 數據線（綠色）
        //        for (int i = 0; i < chart05Data.Count - 1; i++)
        //        {
        //            float x1 = margin + i * pointDistance;
        //            float y1 = height - margin - (float)(chart05Data[i] * chartHeight / maxValue);
        //            float x2 = margin + (i + 1) * pointDistance;
        //            float y2 = height - margin - (float)(chart05Data[i + 1] * chartHeight / maxValue);
        //            e.Graphics.DrawLine(new Pen(Color.Green, 2), x1, y1, x2, y2);
        //        }

        //        // 繪製 1.0um 數據線（藍色）
        //        for (int i = 0; i < chart10Data.Count - 1; i++)
        //        {
        //            float x1 = margin + i * pointDistance;
        //            float y1 = height - margin - (float)(chart10Data[i] * chartHeight / maxValue);
        //            float x2 = margin + (i + 1) * pointDistance;
        //            float y2 = height - margin - (float)(chart10Data[i + 1] * chartHeight / maxValue);
        //            e.Graphics.DrawLine(new Pen(Color.Blue, 2), x1, y1, x2, y2);
        //        }

        //        // 繪製圖例
        //        using (Font font = new Font("Arial", 10))
        //        {
        //            e.Graphics.DrawString("0.3um (Red)", font, Brushes.Red, width - 150, margin);
        //            e.Graphics.DrawString("0.5um (Green)", font, Brushes.Green, width - 150, margin + 20);
        //            e.Graphics.DrawString("1.0um (Blue)", font, Brushes.Blue, width - 150, margin + 40);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.Log($"PictureBoxChart_Paint error: {ex.Message}");
        //    }
        //}

        /// <summary>
        /// 設定指示燈顏色
        /// </summary>
        private void SetIndicatorColor(Control control, System.Drawing.Color color)
        {
            control.BackColor = color;

        }

        /// <summary>
        /// 斷開連接按鈕事件（對應 Command2_Click）
        /// </summary>
        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectClient();
            watch.Restart();
        }

        /// <summary>
        /// 斷開連接輔助方法
        /// </summary>
        private void DisconnectClient()
        {
            try
            {
                timer2.Stop();
                timer1.Stop();

                lock (tcpClientLock)
                {
                    if (networkStream != null)
                    {
                        networkStream.Close();
                        networkStream.Dispose();
                        networkStream = null;
                    }

                    if (tcpClient != null)
                    {
                        tcpClient.Close();
                        tcpClient.Dispose();
                        tcpClient = null;
                    }
                }

                lblClientStatus.Text = "Not Connected";
                statusIndicator_Connect.Status = LightStatus.Disconnected;
                btnConnect.Enabled = true;
                btnTimerToggle.Enabled = false;
                btnSend.Enabled = false;
                btnTimerToggle.Enabled = false;
                comboStockerName.Enabled = true;
            }
            catch (Exception ex)
            {
                Logger.Log($"DisconnectClient error: {ex.Message}");
            }
        }

        /// <summary>
        /// 發送數據按鈕事件（對應 send_Click）
        /// </summary>
        private void BtnSend_Click(object sender, EventArgs e)
        {
            try
            {
                lock (tcpClientLock)
                {
                    if (networkStream != null && tcpClient != null && tcpClient.Connected)
                    {
                        networkStream.Write(wbyte, 0, wbyte.Length);
                        Logger.Log("Data sent");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Send error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Log($"BtnSend_Click error: {ex.Message}");
            }
        }

        /// <summary>
        /// 計時器 1 事件（連接逾時檢查）
        /// </summary>
        private void Timer1_Tick(object sender, EventArgs e)
        {
            // 若無法連上 Server (Timer1.Interval = 5000) 則關閉連結
            //       Label5.Caption = "Client could not find server."
            //'MsgBox "Client could not find server.", vbCritical


            //' 檢查 Winsock 是否已經關閉連結
            //If WskClient.State<> sckClosed Then
            //    WskClient.Close
            //End If


            //cmdConnect.Enabled = True
            //Timer1.Enabled = False
            // lblClientStatus = "Not Connected."
            //if (tcpClient == null)
            //{
            //    tcpClient.Close();
            //    tcpClient.Dispose();
            //    tcpClient = null;
            //    lblClientStatus.Text = "Not Connected";
            //    statusIndicator_Connect.Status = LightStatus.Disconnected;
            //    btnConnect.Enabled = true;
            //    btnTimerToggle.Enabled = false;
            //    btnSend.Enabled = false;
            //    btnTimerToggle.Enabled = false;
            //    comboStockerName.Enabled = true;
            //    timer1.Enabled = false;
            //}
            // 1. 只有在 tcpClient 存在（不為 null）時，才需要執行關閉動作
            if (tcpClient == null || tcpClient.Connected == false)
            {
                try
                {
                    // 2. 徹底釋放通訊資源
                    //tcpClient.Close();
                    // tcpClient.Dispose();


                    this.Invoke(new Action(() =>
                    {
                        lblClientStatus.Text = "Not Connected";

                        // 確保狀態燈與控制項名稱正確
                        statusIndicator_Connect.Status = LightStatus.Disconnected;

                        btnConnect.Enabled = true;
                        btnSend.Enabled = false;
                        btnTimerToggle.Enabled = false;

                        // 斷線後允許使用者重新選擇設備
                        comboStockerName.Enabled = true;

                        ////// 停止自動計時器
                        //timer1.Enabled = false;
                        timer1.Stop();
                        watch.Restart();


                        //if ((DateTime.Now - lastActionTime).TotalSeconds >= 10)
                        //{
                        //    Console.WriteLine("距離上次動作已經超過 10 秒");
                        //    // 更新時間，避免重複觸發
                        //    lastActionTime = DateTime.Now;
                        //    BtnConnect_Click(this, EventArgs.Empty);
                        //}

                    }));


                }
                catch (Exception ex)
                {
                    // 3. 避免關閉異常導致 UI 凍結，建議記錄 Log
                    Logger.Log($"斷開連線時發生異常: {ex.Message}");
                }
                finally
                {
                    // 4. 確保變數回歸初始狀態
                    tcpClient = null;
                }

            }

            // 5. 更新 UI 狀態（這部分無論物件原先是否為 null，在「斷線」邏輯中都應執行）
            //this.Invoke(new Action(() =>
            //{
            //    lblClientStatus.Text = "Not Connected";

            //    // 確保狀態燈與控制項名稱正確
            //    statusIndicator_Connect.Status = LightStatus.Disconnected;

            //    btnConnect.Enabled = true;
            //    btnSend.Enabled = false;
            //    btnTimerToggle.Enabled = false;

            //    // 斷線後允許使用者重新選擇設備
            //    comboStockerName.Enabled = true;

            //    // 停止自動計時器
            //    timer1.Enabled = false;
            //}));


        }

        /// <summary>
        /// 計時器 2 事件（定期發送數據）
        /// </summary>
        /// 
        private void Timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                lock (tcpClientLock)
                {
                    if (tcpClient != null && tcpClient.Connected && networkStream != null)
                    {
                        intloop = 0;
                        networkStream.Write(wbyte, 0, wbyte.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Timer2_Tick error: {ex.Message}");
            }
        }

        /// <summary>
        /// 計時器 3 事件（連接狀態檢查）
        /// </summary>
        private void Timer3_Tick(object sender, EventArgs e)
        {
            try
            {
                lock (tcpClientLock)
                {
                    if (tcpClient != null && tcpClient.Connected)
                    {
                        if (tm_ck > 70)
                            tm_ck = 0;

                        if (tm_ck > k + 2 || tm_ck < k - 2)
                        {
                            DisconnectClient();
                            //BtnConnect_Click(null, null);
                            BtnConnect_Click(this, EventArgs.Empty);
                            tm_ck = 0;
                            k = 0;
                        }

                        tm_ck++;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Timer3_Tick error: {ex.Message}");
            }
        }

        /// <summary>
        /// 計時器開/關按鈕事件（對應 Command1_Click）
        /// </summary>
        private void BtnTimerToggle_Click(object sender, EventArgs e)
        {
            if (timer2.Enabled)
            {
                timer2.Stop();
                btnTimerToggle.Text = "Timer Enable";
            }
            else
            {
                if (int.TryParse(Monitor_time, out int interval))
                {
                    timer2.Interval = interval;
                }
                timer2.Start();
                btnTimerToggle.Text = "Timer Disable";
            }
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            // 更新系統時間
            // lblTime_Main.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            this.Text = $"Particle Monitor V1.0  --  {DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}";

            if ((tcpClient == null || tcpClient.Connected == false) && watch.Elapsed.TotalSeconds > 10 && lblClientStatus.Text == "Not Connected")
            {
                Console.WriteLine("距離上次連線已經超過 10 秒");
                // 更新時間，避免重複觸發
                lastActionTime = DateTime.Now;
                //watch.Restart();
                //// 停止自動計時器
                //timer1.Stop();
                BtnConnect_Click(this, EventArgs.Empty);
            }
        }

        private void queryPage1_Load(object sender, EventArgs e)
        {

        }
    }
}
