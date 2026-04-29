# 程式閃退問題診斷與修復報告

## 問題原因

### 1. **主要問題：缺失 PD.ini 配置檔案**
程式在 `MainForm_Load()` 中嘗試讀取 `PD.ini` 檔案，但該檔案不存在。
- 當 INI 檔案不存在時，`ConfigHelper.GetValue()` 返回空字符串 ""
- 隨後代碼執行 `int.Parse(GlobalData.Monitor_Time)` 時會拋出異常
- 異常未被正確捕獲或處理導致程式閃退

```csharp
// 原始代碼（有問題）
Monitor_time = (int.Parse(GlobalData.Monitor_Time) * 1000).ToString();
// 如果 GlobalData.Monitor_Time = ""，int.Parse() 會拋出 FormatException
```

### 2. **次要問題：QueryPage 初始化失敗**
QueryPage 的建構函數在載入時嘗試連接資料庫讀取 Stocker 列表，但如果資料庫不可用會導致異常。

## 實施的修復

### 1. **改進 MainForm_Load() 的錯誤處理**
✅ 為所有配置值設定預設值，避免空字符串導致的解析失敗
✅ 添加安全的整數解析和驗證
✅ 檢查 INI 檔案是否存在，並向使用者顯示警告
✅ 提供詳細的錯誤日誌和堆棧追蹤

```csharp
// 新的安全代碼
int monitorTimeValue = 1;
if (!string.IsNullOrWhiteSpace(GlobalData.Monitor_Time) && 
    int.TryParse(GlobalData.Monitor_Time, out int parsedValue) && 
    parsedValue > 0)
{
    monitorTimeValue = parsedValue;
}
Monitor_time = (monitorTimeValue * 1000).ToString();
```

### 2. **改進 QueryPage 的初始化**
✅ 添加 DesignMode 檢查，避免設計時模式下的初始化問題
✅ 使用 try-catch 捕獲初始化異常，但不中斷表單載入
✅ 如果資料庫不可用，仍能保持 UI 可用

```csharp
public QueryPage()
{
    InitializeComponent();

    try
    {
        if (DesignMode) return; // 設計時跳過初始化

        InitializeStockerList();
        SetupChart();
        // ... 其他初始化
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
```

### 3. **建立預設 PD.ini 檔案**
✅ 提供預設的 `PD.ini` 檔案，其中包含所有必要的配置項
✅ 設定合理的預設值，使應用程式即使沒有自定義配置也能運行

**檔案位置**: `Particle\PD.ini`

## 改進前後對比

| 項目 | 改進前 | 改進後 |
|-----|-------|-------|
| INI 檔案缺失 | ❌ 程式直接閃退 | ✅ 使用預設值並顯示警告 |
| 解析配置值 | ❌ int.Parse() 可能拋異常 | ✅ TryParse() + 預設值驗證 |
| 錯誤處理 | ❌ 簡單的異常提示 | ✅ 詳細的錯誤日誌和堆棧追蹤 |
| QueryPage 初始化 | ❌ 資料庫異常導致閃退 | ✅ 異常被捕獲，UI 仍可用 |

## 使用者操作指南

### 第一次運行應用程式

1. **如果 PD.ini 檔案不存在**：
   - 應用程式會自動使用預設配置值
   - 顯示「Configuration Warning」對話框
   - 請根據需要修改配置值

2. **自定義配置** (可選)：
   - 編輯 `Particle\PD.ini` 檔案
   - 設定以下參數：
     ```ini
     [common]
     SERVERNAME=你的_SQL_Server
     DATABASENAME=你的_資料庫名稱
     LOGINNAME=你的_登入帳號
     PASSWORD=你的_密碼
     Monitor_Time=監控間隔(秒)
     DB_Write=1(寫入資料庫) 或 0(不寫入)
     STK1_IP=Stocker1_IP
     STK2_IP=Stocker2_IP
     STK3_IP=Stocker3_IP
     STK4_IP=Stocker4_IP
     Alarm_File_Path=警報日誌路徑
     ```

3. **重新啟動應用程式**：
   - 應用程式將使用新的配置值
   - 連接資料庫並初始化 QueryPage

## 測試方法

### 測試 1：無 PD.ini 檔案
```bash
# 刪除 PD.ini 檔案
del Particle\PD.ini

# 運行應用程式
dotnet run
# 預期結果：顯示警告，使用預設值，應用程式正常運行
```

### 測試 2：無資料庫連接
```bash
# 保持 PD.ini，但注釋掉資料庫連接
# DB_Write=0

# 運行應用程式
# 預期結果：應用程式正常運行，QueryPage 可用但顯示空資料
```

### 測試 3：無效的配置值
```ini
[common]
Monitor_Time=invalid_number  # 無效的數字

# 運行應用程式
# 預期結果：使用預設值 1 秒，應用程式繼續運行
```

## 日誌檔案

應用程式會將所有錯誤和警告記錄到：
- **檔案位置**: `Particle\particle.log`
- **內容包括**：
  - 初始化訊息
  - 資料庫連接狀態
  - 配置讀取結果
  - 任何異常和堆棧追蹤

**查看日誌**：
```bash
# 在終端機查看最後的日誌
Get-Content Particle\particle.log -Tail 50
```

## 常見問題排解

### Q: 程式啟動時仍然閃退
A: 檢查以下項目：
1. 查看 `particle.log` 檔案中的詳細錯誤訊息
2. 確認 `PD.ini` 檔案存在並且格式正確
3. 檢查是否有足夠的檔案系統權限
4. 確認 .NET 8 runtime 已正確安裝

### Q: QueryPage 標籤頁顯示為空
A: 這是正常行為，表示：
- 資料庫尚未連接，或
- 尚未執行查詢

點擊「Query」按鈕執行查詢以查看資料。

### Q: 日誌檔案位置找不到
A: 檢查應用程式的工作目錄：
- 檢查 `Application.StartupPath`
- 確保有寫入權限到該目錄
- 嘗試手動建立 `particle.log` 檔案

## 相關修改的檔案

1. **Particle\Forms\MainForm.cs** - 改進 MainForm_Load() 的錯誤處理
2. **Particle\Forms\QueryPage.cs** - 改進建構函數的初始化邏輯
3. **Particle\PD.ini** (新增) - 預設配置檔案

## 後續改進建議

1. ✅ 添加應用程式設定管理 UI
2. ✅ 實現配置驗證機制
3. ✅ 添加更詳細的日誌分級 (Debug, Info, Warning, Error)
4. ✅ 提供配置檔案模板生成工具
5. ✅ 實現自動配置遷移機制
