using System;
using System.Runtime.InteropServices;

namespace Particle.Helpers
{
    /// <summary>
    /// Windows Shell File Operations (Copy, Delete, Move, Rename)
    /// 使用 Windows Shell API 進行檔案操作，支援 Undo/Recycle Bin
    /// </summary>
    public class FileOperationHelper
    {
        // File Operation Flags
        private const int FO_MOVE = 0x1;
        private const int FO_COPY = 0x2;
        private const int FO_DELETE = 0x3;
        private const int FO_RENAME = 0x4;

        // File Operation Options
        private const int FOF_NOCONFIRMATION = 0x10;
        private const int FOF_NOCONFIRMMKDIR = 0x200;
        private const int FOF_ALLOWUNDO = 0x40;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        private struct SHFILEOPSTRUCT
        {
            public IntPtr hwnd;
            public int wFunc;
            public string pFrom;
            public string pTo;
            public ushort fFlags;
            public bool fAnyOperationsAborted;
            public IntPtr hNameMappings;
            public string lpszProgressTitle;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
        private static extern int SHFileOperation([In] ref SHFILEOPSTRUCT lpFileOp);

        /// <summary>
        /// 刪除檔案，可選擇是否允許復原（送至資源回收桶）
        /// </summary>
        public static bool DeleteFile(string filePath, bool allowUndo = true)
        {
            try
            {
                var op = new SHFILEOPSTRUCT
                {
                    hwnd = IntPtr.Zero,
                    wFunc = FO_DELETE,
                    pFrom = filePath + "\0\0", // Null-terminated string
                    pTo = null,
                    fFlags = (ushort)(allowUndo ? (FOF_ALLOWUNDO | FOF_NOCONFIRMATION) : FOF_NOCONFIRMATION),
                    fAnyOperationsAborted = false,
                    hNameMappings = IntPtr.Zero,
                    lpszProgressTitle = null
                };

                int result = SHFileOperation(ref op);
                return result == 0 && !op.fAnyOperationsAborted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DeleteFile error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 複製檔案
        /// </summary>
        public static bool CopyFile(string sourceFile, string destFile, bool overwrite = false)
        {
            try
            {
                var op = new SHFILEOPSTRUCT
                {
                    hwnd = IntPtr.Zero,
                    wFunc = FO_COPY,
                    pFrom = sourceFile + "\0\0",
                    pTo = destFile + "\0\0",
                    fFlags = FOF_NOCONFIRMATION,
                    fAnyOperationsAborted = false,
                    hNameMappings = IntPtr.Zero,
                    lpszProgressTitle = null
                };

                int result = SHFileOperation(ref op);
                return result == 0 && !op.fAnyOperationsAborted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CopyFile error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 移動檔案
        /// </summary>
        public static bool MoveFile(string sourceFile, string destFile)
        {
            try
            {
                var op = new SHFILEOPSTRUCT
                {
                    hwnd = IntPtr.Zero,
                    wFunc = FO_MOVE,
                    pFrom = sourceFile + "\0\0",
                    pTo = destFile + "\0\0",
                    fFlags = FOF_NOCONFIRMATION,
                    fAnyOperationsAborted = false,
                    hNameMappings = IntPtr.Zero,
                    lpszProgressTitle = null
                };

                int result = SHFileOperation(ref op);
                return result == 0 && !op.fAnyOperationsAborted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MoveFile error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 重命名檔案
        /// </summary>
        public static bool RenameFile(string filePath, string newName)
        {
            try
            {
                var op = new SHFILEOPSTRUCT
                {
                    hwnd = IntPtr.Zero,
                    wFunc = FO_RENAME,
                    pFrom = filePath + "\0\0",
                    pTo = newName + "\0\0",
                    fFlags = FOF_NOCONFIRMATION,
                    fAnyOperationsAborted = false,
                    hNameMappings = IntPtr.Zero,
                    lpszProgressTitle = null
                };

                int result = SHFileOperation(ref op);
                return result == 0 && !op.fAnyOperationsAborted;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"RenameFile error: {ex.Message}");
                return false;
            }
        }
    }
}
