# 轉換進度追蹤

## 已完成

### ✅ Phase 1：邏輯層轉換
- [x] Module1.bas 分析完成
- [x] FileOperationHelper.cs 已建立（Shell32 API for 檔案操作）
- [x] ConfigHelper.cs 已建立（Kernel32 API for INI 讀取）
- [x] Logger.cs 已建立（日誌輸出）
- [x] GlobalData.cs 已建立（全域狀態與數據）
- [x] Migration-Analysis.md 已生成（詳細分析報告）

### 📊 轉換統計
| 項目 | VB6 | C# 已轉 | 進度 |
|-----|-----|--------|------|
| Module1.bas | 61 行 | 3 個 Helper 類 | ✅ 100% |
| 全域變數 | 4 個 | GlobalData.cs | ✅ 100% |

---

## 待做

### ⏳ Phase 2：UI 層轉換（主表單）
- [ ] frmClient.frm 轉為 MainForm.cs
  - [ ] 重新設計表單布局（Designer）
  - [ ] 轉換控制項（TextBox, Button, ComboBox, Timer）
  - [ ] Winsock → TcpClient（或保留 ActiveX）
  - [ ] 事件綁定（13 個事件處理方法）
  
### ⏳ Phase 3：圖表轉換
- [ ] 選擇圖表替代方案（Chart.Net、OxyPlot、自繪）
- [ ] Chart.frm 轉換

### ⏳ Phase 4：測試與整合
- [ ] 邏輯單元測試
- [ ] UI 整合測試
- [ ] 網路連線測試
- [ ] 完整 E2E 測試

---

## 關鍵實施說明

### 1. FileOperationHelper
- **用途**：取代 VB6 的 SHFileOperation API
- **支援**：Copy, Delete, Move, Rename（含 Undo 功能）
- **注意事項**：
  - 使用 P/Invoke 呼叫 shell32.dll
  - 字串需以 `\0\0` 結尾（雙重 null）
  - 回傳值 0 = 成功

### 2. ConfigHelper
- **用途**：取代 VB6 的 GetPrivateProfileString API
- **支援**：讀取 INI 檔案設定（支援型別轉換）
- **建議升級**：改用 JSON/XML/App.config，避免 INI 長期維護問題

### 3. Logger
- **用途**：取代 VB6 的 Output_Log
- **行為**：與原邏輯相同（時間戳記 + 訊息），支援自訂檔案路徑

### 4. GlobalData
- **用途**：取代 VB6 Module 的全域變數
- **轉換**：
  - `wbyte()` → `WriteBuffer` (byte[])
  - `rbyte()` → `ReadBuffer` (byte[])
  - `Prices()` → `Prices` (object[])
  - `Prices1()` → `Prices1` (object[])

---

## 主表單事件對應

| VB6 事件 | C# WinForms 對應 |
|---------|------------------|
| Form_Load | MainForm_Load |
| Form_QueryUnload | MainForm_FormClosing |
| cmdConnect_Click | cmdConnect_Click |
| send_Click | send_Click |
| Timer1_Timer | timer1_Tick |
| Timer2_Timer | timer2_Tick |
| Timer3_Timer | timer3_Tick |
| WskClient_Connect | Winsock_Connect_Event（若使用 ActiveX） |
| WskClient_DataArrival | Winsock_DataArrival_Event（若使用 ActiveX） |

---

## 下一步

**建議順序**：
1. 編譯驗證 Helper 類別（Unit Tests）
2. 啟動 WinForms 主表單設計器
3. 逐步遷移 13 個事件處理方法
4. 集成 Winsock（或用 TcpClient）
5. 最後處理圖表與效能優化

---

生成時間：轉換初期
分支：`vb6-to-csharp`
目標完成度：15%（邏輯層）
