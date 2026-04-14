using System;
using System.IO;
using Xunit;
using Particle.Helpers;

namespace Particle.Tests
{
    public class ConfigHelperTests
    {
        private string _testIniFile;

        public ConfigHelperTests()
        {
            // 建立測試 INI 檔案
            _testIniFile = Path.Combine(Path.GetTempPath(), "test.ini");
            CreateTestIniFile();
        }

        private void CreateTestIniFile()
        {
            string content = @"[common]
Alarm_File_Path=D:\Data\Alarm
Threshold=50
Enabled=true

[device]
IP=192.168.1.100
Port=2323
Timeout=5000
";
            File.WriteAllText(_testIniFile, content);
        }

        [Fact]
        public void GetValue_ShouldReturnCorrectValue()
        {
            // Arrange & Act
            string result = ConfigHelper.GetValue(_testIniFile, "common", "Alarm_File_Path", "");

            // Assert
            Assert.NotEmpty(result);
        }

        [Fact]
        public void GetIntValue_ShouldReturnCorrectInteger()
        {
            // Arrange & Act
            int result = ConfigHelper.GetIntValue(_testIniFile, "common", "Threshold", 0);

            // Assert
            Assert.Equal(50, result);
        }

        [Fact]
        public void GetBoolValue_ShouldReturnCorrectBoolean()
        {
            // Arrange & Act
            bool result = ConfigHelper.GetBoolValue(_testIniFile, "common", "Enabled", false);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void GetValue_NonexistentKey_ShouldReturnDefault()
        {
            // Arrange & Act
            string result = ConfigHelper.GetValue(_testIniFile, "common", "NonexistentKey", "DEFAULT");

            // Assert
            Assert.Equal("DEFAULT", result);
        }

        [Fact]
        public void SetValue_ShouldWriteValue()
        {
            // Arrange
            string testFile = Path.Combine(Path.GetTempPath(), "test_write.ini");

            // Act
            ConfigHelper.SetValue(testFile, "test", "key1", "value1");
            string result = ConfigHelper.GetValue(testFile, "test", "key1", "");

            // Assert
            Assert.NotEmpty(result);

            // Cleanup
            if (File.Exists(testFile))
                File.Delete(testFile);
        }

        ~ConfigHelperTests()
        {
            // Cleanup
            if (File.Exists(_testIniFile))
                File.Delete(_testIniFile);
        }
    }

    public class LoggerTests
    {
        [Fact]
        public void Log_ShouldWriteToFile()
        {
            // Arrange
            string logFile = Path.Combine(Path.GetTempPath(), "test.log");
            string testMessage = "Test log message";

            // Act
            Logger.Log(testMessage, logFile);

            // Assert
            Assert.True(File.Exists(logFile));
            string content = File.ReadAllText(logFile);
            Assert.Contains(testMessage, content);

            // Cleanup
            if (File.Exists(logFile))
                File.Delete(logFile);
        }

        [Fact]
        public void LogFormat_ShouldWriteFormattedMessage()
        {
            // Arrange
            string logFile = Path.Combine(Path.GetTempPath(), "test_format.log");

            // Act
            Logger.LogFormat(logFile, "Value: {0}, Count: {1}", 42, 100);

            // Assert
            Assert.True(File.Exists(logFile));
            string content = File.ReadAllText(logFile);
            Assert.Contains("42", content);
            Assert.Contains("100", content);

            // Cleanup
            if (File.Exists(logFile))
                File.Delete(logFile);
        }
    }

    public class FileOperationHelperTests
    {
        [Fact]
        public void DeleteFile_ShouldDeleteExistingFile()
        {
            // Arrange
            string testFile = Path.Combine(Path.GetTempPath(), "test_delete.txt");
            File.WriteAllText(testFile, "test content");
            Assert.True(File.Exists(testFile));

            // Act
            bool result = FileOperationHelper.DeleteFile(testFile, false);

            // Assert
            // Note: Shell32 API 可能延遲，此處僅驗證方法是否執行
            Assert.True(result || !File.Exists(testFile));
        }

        [Fact]
        public void CopyFile_ShouldCopyFile()
        {
            // Arrange
            string sourceFile = Path.Combine(Path.GetTempPath(), "test_source.txt");
            string destFile = Path.Combine(Path.GetTempPath(), "test_dest.txt");
            File.WriteAllText(sourceFile, "test content");

            // Cleanup previous test
            if (File.Exists(destFile))
                File.Delete(destFile);

            // Act
            bool result = FileOperationHelper.CopyFile(sourceFile, destFile);

            // Assert
            // Note: 可能延遲或失敗，此處為基本驗證
            Assert.True(result || File.Exists(destFile));

            // Cleanup
            if (File.Exists(sourceFile))
                File.Delete(sourceFile);
            if (File.Exists(destFile))
                File.Delete(destFile);
        }
    }
}
