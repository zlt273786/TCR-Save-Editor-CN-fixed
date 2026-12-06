# 《全面冲突：抵抗》存档编辑器 — 修复版

> **这是 [yoyorgznxt/TCR-Save-Editor-CN](https://github.com/yoyorgznxt/TCR-Save-Editor-CN) 的修复分支。**
> 原版存在 5 个缺陷，导致「添加资源」功能完全无效。本分支已全部修复并验证。

## 修复内容

| # | 问题 | 原因 | 修复 |
|---|---|---|---|
| 1 | **添加资源后保存无效，重新打开看不到新条目** | `GvasWriter.WriteChanges` 只按固定 offset 原地覆盖数值，新增资源的 `CountValueOffset` 恒为 0，被 `if (offset <= 0) return` 静默跳过 | GUI 的「保存更改」改为调用 `SaveOrchestrator.SaveAll`，重建整个 `CargoItems` 数组 |
| 2 | **保存后的存档自己都读不回来**（`EndOfStreamException`） | `SerializeStructArrayValue` 写出的 `ArrayProperty.size` 只含 elements 字节数，缺少 `count(4)` 与 header 段 | `size = 4 + headerLen + elementsSize` |
| 3 | **城市列表永远空白** | 读取 `SavedGlobalWorld` 时一次性解析约 105 MB 属性树，中途异常即返回 `null` | 新增 `ScanForProperty`，在字节范围内直接定位 `CityAll`，135 ms 完成 |
| 4 | **城市表格不显示任何行** | 阵营筛选项添加的是「全部」，比较时却用「所有」 | 两者都接受 |
| 5 | 空库存城市（`count=0`）处理异常 | `OpenStructArray` 对空数组越界 | 补充空数组处理与 header 借用逻辑 |

## 验证结果

修复后在真实存档（54.9 MB，92 个城市）上验证：

```
给 Sambro 阵营 6 个城市添加 Shell_Heavy = 77777
保存: 54,990,162 → 54,991,188 字节 (+1,026)
重新加载: ✅ 92 城市
Aero_Sambro      ✅ Shell_Heavy=77777
Bypass           ✅ Shell_Heavy=77777
Depo             ✅ Shell_Heavy=77777
Burgau           ✅ Shell_Heavy=77777
small_village_01 ✅ Shell_Heavy=77777
Crossroads2      ✅ Shell_Heavy=77777
```

## 编译

需要 .NET 10 SDK：

```bash
dotnet build -c Release -o ./out
```

## 使用流程（三步缺一不可）

```
① 操作 → 打开存档        选中城市，添加/修改资源
② 操作 → 保存更改        生成 TCR_v85_0_edited.sav
③ 操作 → 安装到游戏      备份原档，用 edited 替换正式存档
```

**只做 ①② 不做 ③，游戏读的还是旧档，看起来就像"没生效"。**

---
《全面冲突：抵抗》(Total Conflict: Resistance) 的存档编辑器
需要 .Net10 运行环境

## qwen3.6翻译，forked from [MaximumLeet/TCR-Save-Editor](https://github.com/MaximumLeet/TCR-Save-Editor/)

# 使用说明
### **1. 操作 > 打开存档**
* 程序会自动打开 TCR 存档目录。
	* 如果无法找到该目录，您需要手动查找存档位置。
* 存档文件通常命名为 "TCR_v85_0.sav"
* "_0" 是您的存档槽位，例如我在第 24 槽的存档会命名为 "TCR_v85_24.sav"

### **2. 编辑数值**
* 从 v1.0.0 开始，强烈建议在向城市添加或移除资源时使用 resource_table.py GUI，因为您需要在那里找到资源 ID。

### **3. 操作 > 保存更改**
* 更改将写入存档文件。
* 如果遇到任何问题
	* 请通过 Discord 或 Steam 联系我。
	* 会显示一条消息说明具体问题。
* 如果没有问题，会显示一条消息确认文件已验证可用。

### **4. 操作 > 安装到游戏**
* 编辑后的存档将被重命名
* 如果原始存档的备份不存在
	* 将在存档目录中创建一个名为 "TCRSEBackup" 的新文件夹
	* 原始存档文件将存储在此处，以防编辑后的存档出现任何问题。

# 已知限制
* 尚不支持编辑军队/营编制。目前仅支持编辑固定数值选项，如资源、人口和阵营范围的属性（政治、权威、稳定、独裁点数）。

# 未来可能添加的功能
* 军队/营编制编辑（添加单位、武器等）
* 欢迎提出任何建议！

# 注意事项
* 运行 .exe 文件时可能会看到 Windows Smart Screen 警告。这是预期行为。这是因为可执行文件未签名且尚无下载记录。这是基于文件的新颖度/识别度的启发式检测，并非发现文件本身有任何问题。
* 查看 [VirusTotal](https://www.virustotal.com/gui/file-analysis/ODM0NjJiMWM4MTc1NzFjYWVhNDA4OTA3Zjk5MmJjMzI6MTc4NjM2ODc3Ng==) 扫描或从源代码构建以确认此构建的完整性。
