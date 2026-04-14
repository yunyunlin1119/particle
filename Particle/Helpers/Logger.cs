using System;
using System.IO;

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
        public static void Log(string message, string filePath = null)
        {
            try
            {
                if (string.IsNullOrEmpty(filePath))
                {
                    // 預設日誌檔案（應用程式根目錄）
                    filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log");
                }

                // 確保目錄存在
                string directory = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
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
    }
}
