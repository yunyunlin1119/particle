# QueryPage 功能實現說明

## 概述
已在 QueryPage 中實現資料庫查詢、圖表視覺化和 Excel 匯出功能。

## 實現的功能

### 1. 資料庫查詢
- **時間範圍篩選**: 使用 DateTimePicker 選擇開始和結束時間
- **Stocker 篩選**: 從下拉選單選擇特定的 Stocker 或查詢全部
- **非同步查詢**: 查詢操作在背景執行，UI 保持響應

### 2. 資料網格顯示
- **DataGridView**: 顯示查詢結果的完整資料列
- **記錄計數**: 顯示查詢結果的總記錄數
- **只讀模式**: 防止使用者直接編輯資料

### 3. 趨勢圖表 (使用 ScottPlot)
- **三條數據線**: 分別顯示 pd_03、pd_05、pd_10 的數據
- **顏色編碼**:
  - 0.3μm (pd_03): 藍色
  - 0.5μm (pd_05): 綠色
  - 1.0μm (pd_10): 紅色
- **時間軸**: X 軸顯示時間戳記
- **圖例**: 自動顯示數據序列標籤

### 4. SPEC 線設定
- **動態 SPEC 值**: 提供三個文字框供使用者輸入 SPEC 值
  - SPEC 0.3μm
  - SPEC 0.5μm
  - SPEC 1.0μm
- **實時更新**: 修改 SPEC 值時圖表立即更新
- **虛線顯示**: SPEC 線以虛線顯示，便於區分
- **顏色對應**: SPEC 線顏色與對應的數據線一致

### 5. 顯示/隱藏控制
- **Show Chart**: 切換是否顯示圖表
- **Show SPEC Line**: 切換是否顯示 SPEC 參考線

### 6. Excel 匯出
- **完整資料匯出**: 匯出查詢結果的所有欄位和資料
- **自動欄位標題**: 使用資料庫欄位名稱作為 Excel 欄位標題
- **自動欄寬調整**: 自動調整 Excel 欄寬以適應內容
- **檔案命名**: 使用時間戳記命名檔案 (ParticleData_yyyyMMdd_HHmmss.xlsx)

## 技術實現細節

### 核心類別和方法

#### QueryPage.cs
- `InitializeStockerList()`: 從資料庫載入 Stocker 列表
- `BtnQuery_Click()`: 非同步查詢資料庫並更新 UI
- `UpdateChart()`: 更新 ScottPlot 圖表
- `AddSpecLines()`: 添加 SPEC 水平參考線
- `ExportToExcel()`: 將資料匯出到 Excel 檔案

#### DatabaseHelper.cs
- `GetStockerList()`: 取得資料庫中所有不同的 Stocker 名稱 (新增)
- `QueryParticleData()`: 根據時間範圍和 Stocker 查詢資料

### 使用的 NuGet 套件
- **ScottPlot.WinForms 5.1.58**: 繪製趨勢圖表
- **EPPlus 7.0.10**: 匯出 Excel 檔案
- **Microsoft.Data.SqlClient 7.0.0**: 資料庫連接

## 使用流程

1. **載入 Stocker**: 應用啟動時自動載入所有可用的 Stocker
2. **設定查詢條件**:
   - 選擇開始和結束時間
   - 選擇要查詢的 Stocker (或全選)
3. **點擊 Query 按鈕**: 執行資料庫查詢
4. **查看結果**:
   - 左側: DataGridView 顯示詳細資料
   - 右側: ScottPlot 圖表顯示趨勢
5. **調整 SPEC 值**: 在 Display Settings 中輸入或修改 SPEC 值，圖表即時更新
6. **控制顯示**: 使用 "Show Chart" 和 "Show SPEC Line" 切換顯示
7. **匯出資料**: 點擊 "Export Excel" 按鈕將資料匯出為 Excel 檔案

## 錯誤處理
- 所有資料庫操作都包含 try-catch 異常處理
- 錯誤訊息記錄到 Logger
- 使用者介面會顯示友善的錯誤提示

## 注意事項
- EPPlus 使用免費版本授權 (NonCommercial)
- SPEC 值必須是有效的數字格式
- 查詢大量資料可能需要時間，UI 會顯示 "Querying..." 提示
- Excel 匯出前請確保有寫入權限到選定的目錄
