# VB6 to C# 移植分析報告

## 專案概況
- **專案名稱**：ParticleClient（粒子監測客戶端）
- **VB6 版本**：1.0
- **目標 .NET 版本**：.NET 10（WinForms）
- **C# 版本**：14.0

## 檔案清單與優先順序

| 檔案名稱 | 類型 | 大小(概略) | 優先順序 | 說明 |
|---------|------|---------|---------|------|
| Module1.bas | 邏輯模組 | 小 | **高** | 純 C# 邏輯，含 API Declare，需轉 DllImport |
| frmClient.frm | 主表單 | 中 | **高** | 主要 UI，需轉 WinForms Form |
| Chart.frm | 圖表表單 | 小 | 中 | 額外表單，後期處理 |
| Client.vbp | 專案檔 | 小 | 低 | 純參考，無需轉換 |

## 發現的特殊依賴

### 1. **API 呼叫（需轉 DllImport）**
```
Module1.bas:
  - SHFileOperation (shell32.dll) → File operations
  - GetPrivateProfileString (kernel32.dll) → INI config read
```

### 2. **COM/ActiveX 控制**
```
Client.vbp references:
  - MSWINSCK.OCX → WinSock control (TCP/IP networking)
  - MSCHRT20.OCX → MS Chart 20.0 (圖表繪製)
  - Microsoft Excel 11.0 Object Library
```

### 3. **主要功能分類**
- **網路**：Winsock TCP/IP 連線（WskClient）
- **UI 圖表**：MSChart1（需轉 Chart.Net/OxyPlot 或自繪）
- **文件操作**：刪除、複製檔案（Windows API）
- **配置管理**：讀取 INI 檔案（Windows API）
- **定時器**：Timer1, Timer2, Timer3（轉 System.Windows.Forms.Timer）

## 轉換策略

### Phase 1：邏輯層（優先）
- [ ] Module1.bas → `ModuleUtils.cs` or `FileHelper.cs` + `ConfigHelper.cs`
  - Declare SHFileOperation → `[DllImport("shell32.dll", ...)]` + P/Invoke wrapper
  - Declare GetPrivateProfileString → `[DllImport("kernel32.dll", ...)]` + wrapper
  - Output_Log → `Logger.Log()`
  - DeleteFile → `FileHelper.Delete()`
  - CTGetProfileString → `ConfigHelper.GetValue()`

### Phase 2：UI 層（主表單）
- [ ] frmClient.frm → `MainForm.cs` (WinForms Form)
  - Winsock → 轉用 `System.Net.Sockets.TcpClient` 或保留 Winsock ActiveX（可選）
  - Timer 控制 → WinForms Timer
  - MSChart → 選擇替代方案（Live Charts, OxyPlot, 或簡單重繪）
  - TextBox/ComboBox → 標準 WinForms 控制
  - PictureBox → 保留（相容）

### Phase 3：配置表單
- [ ] Chart.frm → 轉換或移除（視需求）

### Phase 4：測試與整合
- [ ] 單元測試：邏輯函式
- [ ] 整合測試：Winsock、檔案操作、INI 讀取
- [ ] UI 測試：表單顯示、事件綁定

## 已知陷阱與注意事項

| 項目 | VB6 行為 | C# 做法 | 備註 |
|-----|---------|--------|------|
| API Declare | 直接引用 | P/Invoke + [DllImport] | 需指定 CharSet, CallingConvention |
| Winsock | OCX 控制 | TcpClient / Socket | 功能相同但 API 不同 |
| 檔案操作 | Shell API | System.IO.File / DirectoryInfo | 更安全、跨平台 |
| 定時器 | VB6 Timer | System.Windows.Forms.Timer | 同步，需在 UI 線程 |
| 圖表 | MSChart | 需選替代元件或重繪 | 成本較高 |
| INI 檔 | GetPrivateProfileString | 改用 JSON/XML/App.config | 推薦做法 |
| 字元編碼 | ANSI（Ansi Charset） | UTF-8（建議） | Declare 時指定 CharSet=CharSet.Ansi |

## 建議轉換順序

1. **建立 C# 專案結構**（WinForms .NET 10）
2. **轉換 Module1.bas** → 純邏輯類別 + P/Invoke wrappers
3. **寫單元測試** → 驗證邏輯等效性
4. **轉換主表單** → UI 綁定至邏輯層
5. **選擇圖表方案** → 集成或重新實作
6. **完整測試** → 網路、檔案、配置

## 估計工作量

- Module1 轉換：1-2 小時（P/Invoke 需測試）
- UI 轉換：2-3 小時（重新設計布局）
- 圖表替代：1-2 小時（視選擇的方案）
- 測試與整合：1-2 小時
- **總計**：5-9 小時（含測試）

---
生成日期：分析完成
分支：`vb6-to-csharp`
