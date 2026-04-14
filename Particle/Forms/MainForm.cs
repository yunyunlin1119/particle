using System;
using System.Windows.Forms;
using System.Net.Sockets;
using Particle.Helpers;
using Particle.Models;

namespace Particle.Forms
{
    /// <summary>
    /// 主表單 - 粒子監測客戶端
    /// 對應 VB6 的 frmClient.frm
    /// </summary>
    public partial class MainForm : Form
    {
        // TCP Client
        private TcpClient tcpClient;
        private NetworkStream networkStream;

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

        // 命令資料
        private byte[] wbyte; // 寫入位元組陣列
        private byte[] rbyte; // 讀取位元組陣列

        public MainForm()
        {
            InitializeComponent();
            InitializeControls();
        }

        /// <summary>
        /// 初始化所有控制項（手動創建，因為 VB6 無 Designer）
        /// </summary>
        private void InitializeControls()
        {
            // 這裡將通過 Designer 自動生成，或需要手動創建控制項
            // 暫時使用基本設置
            this.SuspendLayout();

            // 初始化計時器
            timer1 = new System.Windows.Forms.Timer();
            timer1.Interval = 5000;
            timer1.Tick += Timer1_Tick;

            timer2 = new System.Windows.Forms.Timer();
            timer2.Interval = 5000;
            timer2.Tick += Timer2_Tick;

            timer3 = new System.Windows.Forms.Timer();
            timer3.Tick += Timer3_Tick;

            this.ResumeLayout(false);
        }

        /// <summary>
        /// 表單加載事件（對應 Form_Load）
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // 初始化配置檔案路徑
                string appPath = Application.StartupPath;
                pd_log = System.IO.Path.Combine(appPath, "particle.log");
                pd_ini = System.IO.Path.Combine(appPath, "PD.ini");

                // 從 INI 檔案讀取 Alarm 路徑
                alarm_csv = ConfigHelper.GetValue(pd_ini, "common", "Alarm_File_Path", "");

                // 初始化 Combo 列表
                if (comboStockerName != null)
                {
                    comboStockerName.Items.Clear();
                    comboStockerName.Items.AddRange(new[] 
                    {
                        "SA03", "SA04", "SA05", "SA06", "SA07", "SA08", "SA09",
                        "SA10", "SA11", "SA12", "SA13", "SA14", "AGV", "CST"
                    });
                    comboStockerName.SelectedIndex = 0;
                }

                // 初始化計數
                icount = 0;
                cnt_03 = 0;
                cnt_05 = 0;
                cnt_01 = 0;
                k = 0;

                // 重置文本框
                if (txt03Value != null) txt03Value.Text = "0";
                if (txt05Value != null) txt05Value.Text = "0";
                if (txt10Value != null) txt10Value.Text = "0";

                // 讀取規格
                if (txt03Spec != null) tx03_spc = int.TryParse(txt03Spec.Text, out int spec03) ? spec03 : 0;
                if (txt05Spec != null) tx05_spc = int.TryParse(txt05Spec.Text, out int spec05) ? spec05 : 0;
                if (txt10Spec != null) tx10_spc = int.TryParse(txt10Spec.Text, out int spec10) ? spec10 : 0;

                // 初始化命令（十六進制字串轉位元組）
                string cmd = "AA550AFF5100F0F0F0000000FF00\r\n";
                wbyte = System.Text.Encoding.ASCII.GetBytes(cmd);

                // 禁用按鈕（未連接）
                if (btnDisconnect != null) btnDisconnect.Enabled = false;
                if (btnSend != null) btnSend.Enabled = false;
                if (btnTimerToggle != null) btnTimerToggle.Enabled = false;

                // 設定計時器間隔
                if (txtTimerInterval != null && int.TryParse(txtTimerInterval.Text, out int interval))
                {
                    timer2.Interval = interval;
                    timer3.Interval = interval;
                }

                Logger.Log("Application started");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during initialization: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Log($"MainForm_Load error: {ex.Message}");
            }
        }

        /// <summary>
        /// 表單關閉事件（對應 Form_QueryUnload）
        /// </summary>
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 防止非正常關閉（只允許通過按鈕關閉）
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true; // 或可改為要求確認
            }
        }

        /// <summary>
        /// Combo 選擇變化事件（對應 Combo1_Click）
        /// </summary>
        private void ComboStockerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lblClientStatus?.Text != "Connected." && comboStockerName != null)
            {
                string selected = comboStockerName.SelectedItem?.ToString() ?? "";
                string ip = selected switch
                {
                    "SA03" => "192.168.1.103",
                    "SA04" => "192.168.1.104",
                    "SA05" => "192.168.1.99",
                    "SA06" => "192.168.2.106",
                    "SA07" => "192.168.1.107",
                    "SA08" => "192.168.2.108",
                    "SA09" => "192.168.2.109",
                    "SA10" => "192.168.4.110",
                    "SA11" => "192.168.4.99",
                    "SA12" => "192.168.4.112",
                    "SA13" => "192.168.4.113",
                    "SA14" => "192.168.2.114",
                    "AGV" => "192.168.1.104",
                    _ => ""
                };

                if (!string.IsNullOrEmpty(ip) && txtClientIP != null)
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
            else if (lblClientStatus?.Text == "Connected.")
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
                btnDisconnect.Enabled = true;
                btnSend.Enabled = true;

                // 重置計數
                k = 0;
                icount = 0;
                cnt_03 = 0;
                cnt_05 = 0;
                cnt_01 = 0;
                tm_ck = 0;

                // 讀取規格
                if (txt03Spec != null) tx03_spc = int.TryParse(txt03Spec.Text, out int spec03) ? spec03 : 0;
                if (txt05Spec != null) tx05_spc = int.TryParse(txt05Spec.Text, out int spec05) ? spec05 : 0;
                if (txt10Spec != null) tx10_spc = int.TryParse(txt10Spec.Text, out int spec10) ? spec10 : 0;

                // 設定計時器
                if (txtTimerInterval != null && int.TryParse(txtTimerInterval.Text, out int interval))
                {
                    timer3.Interval = interval;
                }

                // 清空訊息
                if (txtMessage != null) txtMessage.Text = "";

                // 設定連線參數
                string host = txtClientIP?.Text ?? "127.0.0.1";
                if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
                    host = "127.0.0.1";

                int port = int.TryParse(txtClientPort?.Text, out int p) ? p : 2323;

                // 檢查是否已連接
                if (tcpClient == null || !tcpClient.Connected)
                {
                    tcpClient = new TcpClient();
                    tcpClient.BeginConnect(host, port, new AsyncCallback(OnConnectComplete), null);
                    if (lblClientStatus != null)
                        lblClientStatus.Text = "Connecting...";
                }
                else
                {
                    MessageBox.Show("Client is already connected!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                if (btnConnect != null)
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
                tcpClient.EndConnect(ar);
                networkStream = tcpClient.GetStream();

                // 開始接收數據
                byte[] buffer = new byte[1024];
                networkStream.BeginRead(buffer, 0, buffer.Length, new AsyncCallback(OnDataReceived), buffer);

                this.Invoke(new Action(() =>
                {
                    if (lblClientStatus != null)
                        lblClientStatus.Text = "Connected.";
                    if (comboStockerName != null)
                        comboStockerName.Enabled = false;
                    if (timer2 != null)
                        timer2.Start();
                }));

                Logger.Log("Connected to server");
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show($"Connection failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (lblClientStatus != null)
                        lblClientStatus.Text = "Not Connected";
                    if (btnConnect != null)
                        btnConnect.Enabled = true;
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
                int bytesRead = networkStream.EndRead(ar);
                if (bytesRead > 0)
                {
                    byte[] buffer = (byte[])ar.AsyncState;
                    string receivedData = System.Text.Encoding.ASCII.GetString(buffer, 0, bytesRead);

                    this.Invoke(new Action(() =>
                    {
                        ProcessReceivedData(receivedData);
                    }));

                    // 繼續接收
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
                    BtnConnect_Click(null, null);
                    return;
                }

                if (data.Length > 95)
                {
                    if (txtMessage != null)
                        txtMessage.Text = data;

                    if (lblClientStatus != null && lblClientStatus.Text != "Connected.")
                        lblClientStatus.Text = "Connected.";

                    // 解析數據
                    try
                    {
                        cnt_03 = int.Parse(data.Substring(38, 8), System.Globalization.NumberStyles.HexNumber);
                        if (txt03Value != null) txt03Value.Text = cnt_03.ToString();

                        if (cnt_03 > tx03_spc)
                            SetIndicatorColor(indicator03, System.Drawing.Color.Red);
                        else
                            SetIndicatorColor(indicator03, System.Drawing.Color.Green);

                        cnt_05 = int.Parse(data.Substring(46, 8), System.Globalization.NumberStyles.HexNumber);
                        if (txt05Value != null) txt05Value.Text = cnt_05.ToString();

                        if (cnt_05 > tx05_spc)
                            SetIndicatorColor(indicator05, System.Drawing.Color.Red);
                        else
                            SetIndicatorColor(indicator05, System.Drawing.Color.Green);

                        cnt_01 = int.Parse(data.Substring(54, 8), System.Globalization.NumberStyles.HexNumber);
                        if (txt10Value != null) txt10Value.Text = cnt_01.ToString();

                        if (cnt_01 > tx10_spc)
                            SetIndicatorColor(indicator10, System.Drawing.Color.Red);
                        else
                            SetIndicatorColor(indicator10, System.Drawing.Color.Green);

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

                        // 圖表更新（待實現，暫時略過 MSChart）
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
        /// 設定指示燈顏色
        /// </summary>
        private void SetIndicatorColor(Control control, System.Drawing.Color color)
        {
            if (control != null)
                control.BackColor = color;
        }

        /// <summary>
        /// 斷開連接按鈕事件（對應 Command2_Click）
        /// </summary>
        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            DisconnectClient();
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

                if (networkStream != null)
                {
                    networkStream.Close();
                    networkStream.Dispose();
                }

                if (tcpClient != null)
                {
                    tcpClient.Close();
                    tcpClient.Dispose();
                    tcpClient = null;
                }

                if (lblClientStatus != null)
                    lblClientStatus.Text = "Not Connected";
                if (btnConnect != null)
                    btnConnect.Enabled = true;
                if (btnDisconnect != null)
                    btnDisconnect.Enabled = false;
                if (btnSend != null)
                    btnSend.Enabled = false;
                if (btnTimerToggle != null)
                    btnTimerToggle.Enabled = false;
                if (comboStockerName != null)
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
                if (networkStream != null && tcpClient.Connected)
                {
                    networkStream.Write(wbyte, 0, wbyte.Length);
                    Logger.Log("Data sent");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Send error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Logger.Log($"BtnSend_Click error: {ex.Message}");
            }
        }

        /// <summary>
        /// 計時器 1 事件（對應 Timer1_Timer，連接逾時檢查）
        /// </summary>
        private void Timer1_Tick(object sender, EventArgs e)
        {
            // 連接逾時檢查邏輯（若需要）
        }

        /// <summary>
        /// 計時器 2 事件（對應 Timer2_Timer，定期發送數據）
        /// </summary>
        private void Timer2_Tick(object sender, EventArgs e)
        {
            try
            {
                if (tcpClient != null && tcpClient.Connected && networkStream != null)
                {
                    intloop = 0;
                    networkStream.Write(wbyte, 0, wbyte.Length);
                }
                else
                {
                    while (!tcpClient.Connected && intloop < 1000)
                    {
                        Application.DoEvents();
                        if (intloop > 1000)
                        {
                            if (tcpClient != null)
                            {
                                tcpClient.Close();
                                tcpClient = new TcpClient();
                                BtnConnect_Click(null, null);
                            }
                            break;
                        }
                        intloop++;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"Timer2_Tick error: {ex.Message}");
            }
        }

        /// <summary>
        /// 計時器 3 事件（對應 Timer3_Timer，連接狀態檢查）
        /// </summary>
        private void Timer3_Tick(object sender, EventArgs e)
        {
            try
            {
                if (tcpClient != null && tcpClient.Connected)
                {
                    if (tm_ck > 70)
                        tm_ck = 0;

                    if (tm_ck > k + 2 || tm_ck < k - 2)
                    {
                        DisconnectClient();
                        BtnConnect_Click(null, null);
                        tm_ck = 0;
                        k = 0;
                    }

                    tm_ck++;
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
                if (btnTimerToggle != null)
                    btnTimerToggle.Text = "Timer Enable";
            }
            else
            {
                if (txtTimerInterval != null && int.TryParse(txtTimerInterval.Text, out int interval))
                {
                    timer2.Interval = interval;
                }
                timer2.Start();
                if (btnTimerToggle != null)
                    btnTimerToggle.Text = "Timer Disable";
            }
        }
    }
}
