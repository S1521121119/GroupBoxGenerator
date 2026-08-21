# GroupBoxGenerator 實作計畫

> 定案規格見 [requirement.md](requirement.md)。本檔只講「怎麼做」與「怎麼驗」。
> 新開對話時，請先讀這兩份檔案再動工。
>
> 撰寫日期：2026-08-21　狀態：**尚未開始實作**

---

## 現況

- `MainForm.Designer.cs` 已有完整 UI 骨架：`txtTextContent`、`btnAnalysis`、`txtSectionName`、`txtSectionComment`、`lstKeyList`、`dgvValueProperty`、`tbAnalysisResult`(`tpConfig`/`tpPreview`)、`btnRendering`、`btnGenerator`、`rtxLogBox`。
- `MainForm.cs` 的 `#region Framework`（SubPanelMode / Layout / 浮動視窗）是共用版面框架，**不動它**。新程式碼一律放在該 region **之後**。
- `BtnAnalysis_Click`、`BtnRendering_Click`、`BtnGenerator_Click` 三個 handler 皆為空白，是本次要填的內容。
- `packages\ini-parser.2.5.2\lib\net20\INIFileParser.dll` 已還原並被 csproj 參考，無需額外安裝。

---

## 步驟

### 1. `SectionModel.cs`（新增）

`SectionModel` / `KeyModel` / `ValueKind` enum。純資料，無 UI 相依。

- `SectionModel`：`Name`、`Comment`、`IList<KeyModel> Keys`
- `KeyModel`：`KeyName`、`Kind`、`RawValue`、`Content`、`IList<string> Options`、`Min`、`Max`、`Comment`
- `ValueKind`：`Text` / `Int` / `Bool` / `Enum`

### 2. `IniAnalyzer.cs`（新增）

`StringIniParser` 解析 → `SectionModel`。

- `Parse(string iniText, out IList<string> warnings)`
- `{a|b|c}` regex：容忍大括號內外空白與其他文字，抽出候選並從 Comment 移除該片段
- 型別推斷（Enum → Bool → Int → Text）
- 註解清理：去 `;` 前綴、trim、多行以 `\r\n` 併接

### 3. `NamingHelper.cs`（新增）

Rendering 與 Generator 共用，避免兩邊命名漂移。

- `ToPascalCase(string)` — `lastMacAddress` → `LastMacAddress`
- `ToDisplayText(string)` — `lastMacAddress` → `Last Mac Address`
- `ToControlName(string prefix, string key)` — `("txt", "lastMacAddress")` → `txtLastMacAddress`
- `ToSafeIdentifier(string)` — 清掉非法識別字字元
- `PrefixOf(ValueKind)` — `Text`→`txt`、`Int`→`nud`、`Bool`→`chk`、`Enum`→`cmb`

### 4. `LayoutMetrics.cs`（新增）

規格第 4 節那組排版常數與尺寸公式。

```csharp
public const int Pad = 12;
public const int RowHeight = 26;
public const int CtrlWidth = 160;
public const int LabelGap = 8;
public const int TitleHeight = 22;

public static int MeasureLabelWidth(IEnumerable<string> labels, Font font);
public static Size MeasureGroupBox(int labelWidth, int keyCount);
public static Point LabelLocation(int rowIndex, int labelWidth);
public static Point CtrlLocation(int rowIndex, int labelWidth);
```

> **為什麼要抽這層**：規格刻意讓 Rendering 與 Generator 互不依賴，因此兩邊各自算座標會有漂移風險 —— 預覽看到的版面跟產出的程式碼可能不一致。抽成共用常數可在不建立依賴的前提下保證一致；`NamingHelper` 同理。

### 5. `GroupBoxRenderer.cs`（新增）

`SectionModel` → `GroupBox` 控制項樹，給 Rendering 用。

- `Build(SectionModel model, ToolTip toolTip)` → `GroupBox`
- 依 `ValueKind` 建 TextBox / NumericUpDown / CheckBox / ComboBox
- NumericUpDown 套用 `KeyModel.Min` / `Max`
- ComboBox `DropDownStyle = DropDownList`，`Items` 來自 `Options`，選中 `Content`
- CheckBox `Text = ""`
- Label 右對齊、掛 tooltip（兩行格式，無註解時只留第一行）

### 6. `CodeGenerator.cs`（新增）

`SectionModel` + Namespace + BaseName → 三個檔的字串內容（`StringBuilder`）。

- `GenerateControl(...)` → `{Base}SettingControl.cs`
- `GenerateDesigner(...)` → `{Base}SettingControl.Designer.cs`
- `GeneratePresenter(...)` → `{Base}Presenter.cs`（enum + POCO + Presenter 三個類別同檔）
- Designer 的座標一律呼叫 `LayoutMetrics`
- Update/Get 方法照規格的 `Action` + 局部變數固定結構逐 Key 展開

### 7. `MainForm.Designer.cs`（修改）

重排 `tpConfig`：

- 新增 `lblSection`、`lblNamespace`/`txtNamespace`、`lblBaseName`/`txtBaseName`、`lblComment`
- `dgvValueProperty` 設兩欄 `colProperty`（唯讀）/ `colValue`
- 新增 `ttKeyInfo`（`ToolTip` 元件，給 Preview 用）

### 8. `MainForm.cs`（修改）

- `Log(string line)` — 依規格格式寫 `rtxLogBox`
- `BtnAnalysis_Click` — 呼叫 `IniAnalyzer`，填 Config 分頁，`txtNamespace` 預設 `CustomSetting`、`txtBaseName` 預設 `PascalCase(Section)`
- `lstKeyList.SelectedIndexChanged` — 刷新 `dgvValueProperty` 七列，依 Type 置灰不適用的列
- `dgvValueProperty.CellValidating` / `CellEndEdit` — 即時驗證、標紅、設 `ErrorText`、Log
- `BtnRendering_Click` — 驗證 → `tpPreview.Controls.Clear()` → `GroupBoxRenderer.Build` → 切分頁
- `BtnGenerator_Click` — 驗證 → `FolderBrowserDialog` → 同名檔確認 → `CodeGenerator` 寫三檔 → Log

### 9. `GroupBoxGenerator.csproj`（修改）

為每個新增 .cs 加 `<Compile Include>`，並補 `<None Include="docs\implementation-plan.md" />`。

---

## 驗證

### 建置

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" GroupBoxGenerator.csproj /p:Configuration=Debug /v:minimal
```

須零錯誤零警告。

### 手動端對端

跑 `bin\Debug\GroupBoxGenerator.exe`，貼入測試 ini：

```ini
[General]
; 上次連線的網卡位址
lastMacAddress=C0:18:50:91:34:73
recentVersion=1.0.0.911
; 連線型態 { mock | real |sim } 預設 mock
type=mock
; 記錄等級
hostCallLogLevel=0
enableTrace=false

[Network]
timeout=3000
```

逐項檢查：

| # | 動作 | 預期 |
|---|---|---|
| 1 | 按 Analysis | `txtSectionName` = `General`；Log 出現 `WARN ignored section: Network`；`lstKeyList` 5 筆 |
| 2 | 點 `type` | `Type=Enum`、`Options=mock,real,sim`、`Content=mock`、`Comment=連線型態 預設 mock`；Min/Max 置灰 |
| 3 | 點 `hostCallLogLevel` | `Type=Int`、Min/Max 可編輯、Options 置灰 |
| 4 | 點 `enableTrace` | `Type=Bool` |
| 5 | 清空 `type` 的 Options 並離開 cell | 該格轉紅 + ErrorText；按 Rendering 被擋下並 Log ERROR |
| 6 | 還原 Options 後按 Rendering | 切到 Preview 看到 GroupBox；`type` 可下拉、`enableTrace` 是無文字 CheckBox、`hostCallLogLevel` 是 NumericUpDown |
| 7 | hover `Type` 標籤 | 顯示兩行 tooltip（Key Name + Comment） |
| 8 | hover `Recent Version` 標籤 | 只顯示一行（該 key 無註解） |
| 9 | 再按一次 Rendering | 不會疊圖 |
| 10 | 按 Generator | 選目錄後產出三檔 |
| 11 | 再按一次 Generator 選同目錄 | 跳覆寫確認 MessageBox |

### 產出物回檢

把產出的三個檔拖進空白 WinForms 測試專案，確認：

- 可編譯，零警告
- Visual Studio Designer 能開啟 `GeneralSettingControl` 並正常顯示版面
- `ctrl.Presenter.Pull()` 後 `ctrl.Presenter.Setting` 取得的值正確
- 從背景執行緒呼叫 `ctrl.UpdateTypeValue(...)` 不會拋 `InvalidOperationException`

---

## 待辦追蹤

- [ ] 步驟 1–6：新增六個 .cs
- [ ] 步驟 7：`MainForm.Designer.cs` 重排 tpConfig
- [ ] 步驟 8：`MainForm.cs` 三個 handler
- [ ] 步驟 9：csproj
- [ ] 驗證：建置
- [ ] 驗證：手動端對端 11 項
- [ ] 驗證：產出物回檢
