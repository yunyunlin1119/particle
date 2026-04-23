using System;
using System.IO;
using System.Text;

namespace Particle.Helpers
{
    /// <summary>
    /// 簡單日誌輔助類別（取代 VB6 Output_Log）
    /// </summary>
    public class Logger
    {
        /// <summary>
        /// 輸出日誌至檔案
        /// </summary>
        public static void Log(string message, string? filePath = null)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    // 預設日誌檔案（應用程式根目錄）
                    filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log");
                }

                // 確保目錄存在
                //string directory = Path.GetDirectoryName(filePath);
                //if (!Directory.Exists(directory))
                //{
                //    Directory.CreateDirectory(directory);
                //}
                string? directory = Path.GetDirectoryName(filePath); // 使用 string? 代表可能為 null

                // 檢查 directory 不為空且不是空字串
                if (!string.IsNullOrEmpty(directory))
                {
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                }

                // 以附加模式寫入
                using (StreamWriter writer = new StreamWriter(filePath, append: true))
                {
                    writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Logger error: {ex.Message}");
            }
        }

        /// <summary>
        /// 輸出日誌至檔案（支援格式化）
        /// </summary>
        public static void LogFormat(string filePath, string format, params object[] args)
        {
            Log(string.Format(format, args), filePath);
        }

        public static void WriteParticleLog(String logMsg, String logPath)
        {
        
            //檔案名稱 使用現在日期
            String logFileName = DateTime.Now.Year.ToString() + int.Parse(DateTime.Now.Month.ToString()).ToString("00") + int.Parse(DateTime.Now.Day.ToString()).ToString("00") + ".csv";

            //Log檔內的時間 使用現在時間
            String nowTime = int.Parse(DateTime.Now.Hour.ToString()).ToString("00") + ":" + int.Parse(DateTime.Now.Minute.ToString()).ToString("00") + ":" + int.Parse(DateTime.Now.Second.ToString()).ToString("00");

            if (!Directory.Exists(logPath))
            {
                //建立資料夾
                Directory.CreateDirectory(logPath);
            }

            //if (!File.Exists(logPath + "\\" + logFileName))
            //{
            //    //建立檔案
            //    File.Create(logPath + "\\" + logFileName).Close();
            //}


            bool isNewFile = !File.Exists(logPath + "\\" + logFileName);

            // UTF-8 with BOM（Excel 最穩）
            using (var sw = new StreamWriter(logPath + "\\" + logFileName, true, new UTF8Encoding(true)))
            {
                // ⭐ 新檔案時先寫標頭（非常重要）
                if (isNewFile)
                {
                    sw.WriteLine("STK_NAME,Time,Pd_03,Pd_05,Pd_10");
                }
                sw.WriteLine(logMsg);
              
            }
        }


    }
}
