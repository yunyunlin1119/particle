namespace Particle.Models
{
    /// <summary>
    /// 應用程式全域狀態與數據
    /// 取代 VB6 Module1 的全域陣列 (wbyte, rbyte, Prices, Prices1)
    /// </summary>
    public static class GlobalData
    {
        /// <summary>
        /// 寫入位元組陣列（用於網路傳輸或資料處理）
        /// </summary>
        public static byte[] WriteBuffer { get; set; } = new byte[0];

        /// <summary>
        /// 讀取位元組陣列（用於網路接收或資料處理）
        /// </summary>
        public static byte[] ReadBuffer { get; set; } = new byte[0];

        /// <summary>
        /// 價格陣列 1（原 Prices()）
        /// </summary>
        public static object[] Prices { get; set; } = new object[0];

        /// <summary>
        /// 價格陣列 2（原 Prices1()）
        /// </summary>
        public static object[] Prices1 { get; set; } = new object[0];

        public static string SERVERNAME="";
        public static string Monitor_Time="";
        public static string DATABASENAME="";
        public static string LOGINNAME = "";
        public static string PASSWORD = "";
        public static string DB_Write = "";
        public static String logPath = Application.StartupPath + "\\log"; //Log目錄
        public static string STK1 = "";
        public static string STK2 = "";
        public static string STK3 = "";
        public static string STK4 = "";
    }
}
