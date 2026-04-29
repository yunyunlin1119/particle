# Particle Query 功能说明

## 概述
Query 页面提供了对 Particle 数据库中粒子数据的查询、展示和导出功能。

## 功能特性

### 1. 数据查询
- **Stocker 选择**: 可以选择特定的存储器（SA03, SA04, SA05, SA06）或查询所有存储器
- **时间范围**: 支持按开始和结束时间筛选数据
- **数据显示**: 查询结果显示在表格中，包含以下列：
  - Stocker：存储器名称
  - Time：测量时间
  - 0.3um：0.3微米粒子计数
  - 0.5um：0.5微米粒子计数
  - 1.0um：1.0微米粒子计数

### 2. 趋势图表展示
- 自动生成粒子数据趋势图表
- 三条数据线分别代表三个微米级别的粒子计数：
  - 红线：0.3um
  - 绿线：0.5um
  - 蓝线：1.0um
- 支持显示/隐藏图表（Show Chart 复选框）

### 3. SPEC 警示线
- 在图表上显示 SPEC 限制线（虚线）
- 可配置的 SPEC 值：
  - 0.3um SPEC（默认：30）
  - 0.5um SPEC（默认：10）
  - 1.0um SPEC（默认：1）
- 通过 "Show SPEC Line" 复选框控制显示/隐藏
- 修改 SPEC 值后，图表会自动更新

### 4. Excel 导出
- 支持将查询结果导出为 Excel 文件（.xlsx 格式）
- Excel 文件包含两个工作表：
  - **ParticleData**: 包含所有查询数据，带有格式化的标题行
  - **SPEC**: 包含当前的 SPEC 设置值
- 自动生成文件名：ParticleData_yyyyMMdd_HHmmss.xlsx

## 使用流程

1. **打开 Query 页面**: 从主程序的 Tab Control 中点击 "Query" 标签页

2. **设置查询条件**:
   - 从 Stocker 下拉列表中选择目标存储器
   - 设置开始时间和结束时间
   - 点击 "Query" 按钮执行查询

3. **查看数据**:
   - 左侧表格显示查询结果
   - 右侧图表显示数据趋势

4. **调整显示**:
   - 使用 "Show Chart" 复选框控制图表显示
   - 使用 "Show SPEC Line" 复选框控制 SPEC 线显示
   - 修改 SPEC 值来改变警示线位置

5. **导出数据**:
   - 点击 "Export Excel" 按钮
   - 选择保存位置和文件名
   - 数据将被导出为 Excel 格式

## 技术实现

### 数据查询
- 使用 SQL Server 数据库查询
- 支持按 Stocker 名称和时间范围过滤
- 返回 DataTable 或列表格式的数据

### 图表显示
- 使用 ScottPlot 库绘制趋势图
- 自动处理时间序列 X 轴
- 支持显示 SPEC 警示线

### Excel 导出
- 使用 EPPlus 库生成 Excel 文件
- 包含数据格式化和样式设置
- 自动调整列宽以适应内容

## API 参考

### DatabaseHelper 新增方法

#### QueryParticleData
```csharp
public static DataTable QueryParticleData(string stkName, DateTime startTime, DateTime endTime)
```
按条件查询粒子数据并返回 DataTable

#### QueryParticleDataAsList
```csharp
public static List<(DateTime Time, int Value03, int Value05, int Value10)> QueryParticleDataAsList(string stkName, DateTime startTime, DateTime endTime)
```
按条件查询粒子数据并返回元组列表

## 注意事项

1. 确保数据库连接正确配置（在 PD.ini 中）
2. 查询的时间范围不应过大以避免查询性能问题
3. Excel 导出需要充分的磁盘空间
4. SPEC 值应为正整数
