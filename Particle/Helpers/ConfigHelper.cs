using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Particle.Helpers
{
    /// <summary>
    /// INI 檔案讀取輔助類別
    /// 使用 Windows API GetPrivateProfileString 讀取 INI 設定
    /// </summary>
    public class ConfigHelper
    {
        private const int BUFFER_SIZE = 256;

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int GetPrivateProfileString(
            string lpApplicationName,
            string lpKeyName,
            string lpDefault,
            StringBuilder lpReturnedString,
            int nSize,
            string lpFileName);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern bool WritePrivateProfileString(
            string lpApplicationName,
            string lpKeyName,
            string lpString,
            string lpFileName);

        /// <summary>
        /// 從 INI 檔案讀取設定值
        /// </summary>
        /// <param name="configFileName">INI 檔案路徑</param>
        /// <param name="section">區段名稱</param>
        /// <param name="key">鍵名稱</param>
        /// <param name="defaultValue">預設值（若找不到時）</param>
        /// <returns>設定值</returns>
        public static string GetValue(string configFileName, string section, string key, string defaultValue = "")
        {
            try
            {
                StringBuilder buffer = new StringBuilder(BUFFER_SIZE);
                int length = GetPrivateProfileString(section, key, defaultValue, buffer, BUFFER_SIZE, configFileName);

                if (length > 0)
                {
                    return buffer.ToString(0, length);
                }
                return defaultValue;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetValue error: {ex.Message}");
                return defaultValue;
            }
        }

        /// <summary>
        /// 從 INI 檔案讀取整數設定
        /// </summary>
        public static int GetIntValue(string configFileName, string section, string key, int defaultValue = 0)
        {
            string value = GetValue(configFileName, section, key, defaultValue.ToString());
            if (int.TryParse(value, out int result))
            {
                return result;
            }
            return defaultValue;
        }

        /// <summary>
        /// 從 INI 檔案讀取布林設定
        /// </summary>
        public static bool GetBoolValue(string configFileName, string section, string key, bool defaultValue = false)
        {
            string value = GetValue(configFileName, section, key, defaultValue.ToString()).ToLower();
            if (value == "true" || value == "1" || value == "yes")
            {
                return true;
            }
            if (value == "false" || value == "0" || value == "no")
            {
                return false;
            }
            return defaultValue;
        }

        /// <summary>
        /// 寫入設定值至 INI 檔案
        /// </summary>
        public static bool SetValue(string configFileName, string section, string key, string value)
        {
            try
            {
                return WritePrivateProfileString(section, key, value, configFileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SetValue error: {ex.Message}");
                return false;
            }
        }
    }
}
