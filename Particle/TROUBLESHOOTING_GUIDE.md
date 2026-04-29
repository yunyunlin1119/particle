# 程式故障排除指南

## ✅ 已修復的問題

### 問題 1: 缺失 PD.ini 檔案導致程式閃退
**症狀**：應用程式啟動後立即閃退，沒有錯誤訊息

**根本原因**：
- `MainForm_Load()` 試圖讀取 `PD.ini` 檔案
- 檔案不存在時，配置值為空字符串
- 執行 `int.Parse("")` 時拋出 `FormatException`

**修復方案**：
✅ 為所有配置參數設定合理的預設值
✅ 使用 `TryParse()` 安全解析整數
✅ 建立 `PD.ini` 範本檔案
✅ 檔案不存在時顯示友善警告

### 問題 2: QueryPage 初始化失敗
**症狀**：TabPage2 (QueryPage) 載入時閃退

**根本原因**：
- QueryPage 建構函數嘗試連接資料庫
- 資料庫不可用時異常未被捕獲

**修復方案**：
✅ 添加 try-catch 包裝初始化代碼
✅ 檢查 DesignMode 避免設計時問題
✅ 異常被捕獲但不中斷 UI 載入

### 問題 3: 無全域異常處理
**症狀**：後台線程異常導致無聲閃退

**根本原因**：
- UI 線程和後台線程異常未被全域捕獲
- 使用者無法看到錯誤訊息

**修復方案**：
✅ 在 `Program.Main()` 添加全域異常處理器
✅ 記錄所有未處理異常到日誌
✅ 向使用者顯示詳細錯誤訊息

---

## 🔍 故障排除流程

### 步驟 1: 檢查基本要求
```bash
# 確認 .NET 8 已安裝
dotnet --version

# 確認專案結構完整
ls Particle\

# 確認必要檔案存在
Test-Path "Particle\PD.ini"  # 應該返回 True
```

### 步驟 2: 查看詳細錯誤訊息
如果程式閃退或顯示錯誤對話框：

1. **記錄錯誤訊息**：
   - 複製完整的錯誤訊息文本
   - 記錄堆棧追蹤 (Stack Trace)

2. **檢查日誌檔案**：
   ```bash
   Get-Content "Particle\particle.log" -Tail 50
   ```

3. **識別問題所在**：
   - 資料庫連接？
   - 檔案系統權限？
   - 配置值無效？

### 步驟 3: 使用偵錯模式運行
```bash
# 在 Visual Studio 中運行，F5 啟動偵錯
# 或命令行：
dotnet run --configuration Debug

# 異常會立即停止執行，顯示詳細信息
```

### 步驟 4: 驗證配置檔案
```bash
# 檢查 PD.ini 內容
Get-Content "Particle\PD.ini"

# 確認所有必要的欄位都存在
# [common] 區段應包含：
# - SERVERNAME
# - DATABASENAME
# - Monitor_Time
# - 等等...
```

---

## 🛠️ 常見問題與解決方案

### Q1: 應用程式啟動時閃退

**可能原因 1: PD.ini 檔案缺失**
```
症狀: 立即閃退
解決: 檢查 Particle\PD.ini 是否存在
     如果不存在，程式應該使用預設值並顯示警告
     手動複製 PD.ini 到應用程式目錄
```

**可能原因 2: 無效的配置值**
```
症狀: 啟動時顯示錯誤對話框
解決: 編輯 PD.ini，確保：
     - Monitor_Time 是正整數
     - SERVERNAME 不為空
     - 所有路徑使用雙反斜杠 \\
```

**可能原因 3: 檔案系統權限**
```
症狀: 無法創建日誌檔案
解決: 確保應用程式有寫入權限
     - 以管理員身份運行
     - 檢查資料夾權限
```

### Q2: QueryPage 標籤頁為空或無法載入

**解決步驟**：
1. 檢查資料庫連接設定：
   ```bash
   Get-Content "Particle\PD.ini" | Select-String "SERVERNAME|DATABASENAME"
   ```

2. 測試資料庫連接：
   ```powershell
   # 使用 sqlcmd 測試
   sqlcmd -S "SERVER_NAME" -U "LOGIN_NAME" -P "PASSWORD" -d "DATABASE_NAME" -Q "SELECT @@VERSION"
   ```

3. 檢查資料庫中是否有資料：
   ```sql
   SELECT COUNT(*) FROM omron_pd_rawdata
   ```

4. 查看日誌中的詳細錯誤：
   ```bash
   Get-Content "Particle\particle.log" | Select-String "QueryPage\|Database"
   ```

### Q3: 應用程式運行緩慢

**可能原因**：
- Monitor_Time 設置過小（< 100 毫秒）
- 資料庫查詢返回過多資料
- TCP 連接超時未設置

**解決**：
1. 增加 Monitor_Time（建議 1000+ 毫秒）
2. 在查詢中添加時間範圍限制
3. 檢查網路連接延遲

### Q4: 日誌檔案位置找不到

**檢查步驟**：
```powershell
# 查找應用程式實際運行位置
[System.Diagnostics.Process]::GetCurrentProcess().MainModule.FileName

# 或查看 Application.StartupPath
# 應該在: Particle\bin\Debug\net8.0-windows 或類似目錄
```

### Q5: 無法連接到 SQL Server

**診斷步驟**：
1. 確認 SQL Server 正在運行：
   ```powershell
   Get-Service MSSQLSERVER | Select-Object Status
   ```

2. 測試連接字符串：
   ```csharp
   // 在 QueryWindow 的 Immediate 中運行
   new System.Data.SqlClient.SqlConnection("Server=...").Open();
   ```

3. 檢查防火牆設定：
   - SQL Server 預設使用 1433 埠
   - 確認埠是否開放

---

## 📋 系統要求檢查清單

- [ ] .NET 8 已安裝 (`dotnet --version`)
- [ ] Visual Studio 2026 Community 或更新版本
- [ ] SQL Server Express 或更高版本（如需要）
- [ ] 足夠的磁碟空間（> 1 GB）
- [ ] 網路連接（用於資料庫連接）
- [ ] 檔案系統寫入權限

---

## 🚀 安全運行步驟

### 首次運行
1. 確保 `PD.ini` 存在
2. 檢查配置值是否正確
3. 以普通使用者身份運行（不需要管理員）
4. 查看是否顯示配置警告

### 後續運行
1. 如果多次出現相同錯誤，查看日誌
2. 備份 `PD.ini` 以防止意外修改
3. 定期檢查 `particle.log` 大小

---

## 💾 備份與恢復

### 備份重要檔案
```bash
# 備份配置
Copy-Item "Particle\PD.ini" "Particle\PD.ini.backup"

# 備份日誌
Copy-Item "Particle\particle.log" "Particle\particle.log.backup"
```

### 恢復預設配置
```bash
# 刪除自訂配置
Remove-Item "Particle\PD.ini"

# 應用程式會使用預設值
# 手動編輯後重啟應用程式
```

---

## 📞 進階支援

如果以上步驟無法解決問題，請收集以下訊息：

1. **完整錯誤訊息** (包括堆棧追蹤)
2. **`particle.log` 的相關部分**
3. **`PD.ini` 的內容** (隱蔽敏感資訊)
4. **系統信息**：
   ```powershell
   $PSVersionTable
   [System.Runtime.InteropServices.RuntimeInformation]::OSDescription
   dotnet --version
   ```
5. **重現步驟** (詳細說明如何觸發錯誤)

---

## 📝 變更日誌

### v2.0 (修復版本)
- ✅ 修復 PD.ini 缺失導致的閃退
- ✅ 改進錯誤處理和日誌記錄
- ✅ 添加全域異常捕獲
- ✅ 建立預設配置檔案
- ✅ 改進 QueryPage 初始化

### v1.0 (原始版本)
- 初始實現
- 已知問題：程式無故閃退
