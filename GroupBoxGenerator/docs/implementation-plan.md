# GroupBoxGenerator 實作計畫

> 定案規格見 [requirement.md](requirement.md)。本檔只講「怎麼做」與「怎麼驗」。
> 新開對話時，請先讀這兩份檔案再動工。
>
> 撰寫日期：2026-08-21　狀態：**實作完成**（建置零錯零警告，五組自動測試 194 項全過）
> 修訂：2026-08-21 — 加入 Script 中間層（步驟 5–7、9–13）。
> 修訂：2026-08-24 — ToPlain 反寫、Double 型別、Type 切換顯示／隱藏、Analysis 自動 Rendering、Copy 到設計工具（步驟 A–F）。
> 修訂：2026-08-28 — 輸入控制項 Anchor、GroupBox Dock、`FolderSelectDialog`、應用程式圖示（步驟 G）。
> 修訂：2026-11-09 — UI 重排（Export／File 選單／Config 子分頁）、Export 前確認視窗、Type 切換立即生效、Costura 單一 exe（步驟 H）。
> 修訂：2026-11-09（二）— ToPlain 改為 Update、按鈕依內容啟用、四個預設名改名（步驟 I）。

---

## 現況

- `MainForm.Designer.cs` 已有完整 UI 骨架：`txtTextContent`、`btnAnalysis`、`txtSectionName`、`txtSectionComment`、`lstKeyList`、`dgvValueProperty`、`tbAnalysisResult`(`tpConfig`/`tpPreview`)、`btnRendering`、`btnGenerator`、`rtxLogBox`。
- `MainForm.cs` 的 `#region Framework`（SubPanelMode / Layout / 浮動視窗）是共用版面框架，**不動它**。新程式碼一律放在該 region **之後**。
- `BtnAnalysis_Click`、`BtnRendering_Click`、`BtnGenerator_Click` 三個 handler 皆為空白，是本次要填的內容。
- `packages\ini-parser.2.5.2\lib\net20\INIFileParser.dll` 已還原並被 csproj 參考，無需額外安裝。
- `Newtonsoft.Json` **尚未加入專案**，見步驟 0。
- `Program.cs` 還寫著 `new Form1()`（專案模板改名時漏改），**專案本來就建置不過**，需一併修成 `new MainForm()`。

---

## 資料流與相依方向

```
IniAnalyzer ──▶ SectionModel ──┐
                               ├──▶ ScriptBuilder ──▶ GenerationScript ──┬──▶ GroupBoxRenderer ──▶ Preview
Config 分頁 (Namespace/BaseName)┘        ▲                                └──▶ CodeGenerator    ──▶ 三個 .cs
                                        │
                        NamingHelper / LayoutMetrics
                        （只有這一步能用）
```

**硬性規則**：`CodeGenerator.cs` 與 `GroupBoxRenderer.cs` **不得** `using` 或呼叫 `NamingHelper` / `LayoutMetrics`，也不得引用 `SectionModel`。違反就代表 Script 不自足。這條在 code review 時逐檔檢查。

---

## 步驟

> 步驟 0–13 是第一輪（2026-08-21）的內容，描述的是當時的狀態。
> 第二輪（2026-08-24）的 Double / ToPlain / 適用性 / Copy 見文末的 A–F；
> 2026-08-28 的 G、2026-11-09 的 H 與 I 再往後疊。**有衝突時以較晚的步驟為準**——
> 尤其 H 拿掉了 `btnRendering`、把 `btnGenerator` 改成 `btnExport`、把 Load／Save Script 搬到 File 選單。

### 0. `Newtonsoft.Json` 加入專案（前置）

13.0.3 已在全域 NuGet 快取（`%USERPROFILE%\.nuget\packages\newtonsoft.json\13.0.3`）。比照 ini-parser 的作法放進 `packages\`：

```powershell
$src = "$env:USERPROFILE\.nuget\packages\newtonsoft.json\13.0.3"
$dst = "C:\Users\jeff.wk.lin\source\repos\GroupBoxGenerator\packages\Newtonsoft.Json.13.0.3"
New-Item -ItemType Directory -Force "$dst\lib\net45" | Out-Null
Copy-Item "$src\lib\net45\Newtonsoft.Json.dll" "$dst\lib\net45\"
```

然後：

- `packages.config` 加 `<package id="Newtonsoft.Json" version="13.0.3" targetFramework="net48" />`
- csproj 加 `<Reference Include="Newtonsoft.Json"><HintPath>..\packages\Newtonsoft.Json.13.0.3\lib\net45\Newtonsoft.Json.dll</HintPath></Reference>`

驗證：建置後 `bin\Debug\Newtonsoft.Json.dll` 存在。

### 1. `SectionModel.cs`（新增）

`SectionModel` / `KeyModel` / `ValueKind` enum。純資料，無 UI 相依。**只服務 Analysis → Config 分頁這一段**，Script 之後不再出現。

- `SectionModel`：`Name`、`Comment`、`IList<KeyModel> Keys`
- `KeyModel`：`KeyName`、`Kind`、`RawValue`、`Content`、`IList<string> Options`、`Min`、`Max`、`Comment`
- `ValueKind`：`Text` / `Int` / `Bool` / `Enum`

### 2. `IniAnalyzer.cs`（新增）

`IniDataParser` 解析 → `SectionModel`。

- `Parse(string iniText, out IList<string> warnings)`
- `{a|b|c}` regex：容忍大括號內外空白與其他文字，抽出候選並從 Comment 移除該片段
- 型別推斷（Enum → Bool → Int → Text；Bool 只認 true/false/yes/no，`0`/`1` 留給 Int）
- 註解清理：去 `;` 前綴、trim、多行以 `\r\n` 併接

### 3. `NamingHelper.cs`（新增）

**只有 `ScriptBuilder` 可以用。**

- `ToPascalCase(string)` — `lastMacAddress` → `LastMacAddress`
- `ToDisplayText(string)` — `lastMacAddress` → `Last Mac Address`
- `ToControlName(string prefix, string key)` — `("txt", "lastMacAddress")` → `txtLastMacAddress`
- `ToSafeIdentifier(string)` — 清掉非法識別字字元
- `IsValidIdentifier(string)` — 給 `ScriptValidator` 用的合法性檢查（這一支是唯一例外，validator 可呼叫）
- `PrefixOf(ValueKind)` — `Text`→`txt`、`Int`→`nud`、`Bool`→`chk`、`Enum`→`cmb`

### 4. `LayoutMetrics.cs`（新增）

規格第 5 節那組排版常數與尺寸公式。**只有 `ScriptBuilder` 可以用**，算完的結果寫進 Script。

```csharp
public const int Pad = 10;          // 外框線到內容：左、右、下
public const int LabelGap = 10;
public const int CtrlWidth = 160;
public const int LabelHeight = 26;
public const int RowMargin = 6;     // Margin(3,3,3,3) 的上緣加下緣
public const int TopMargin = 3;     // 第一列的上緣
public const int LabelSlack = 8;

public static int MeasureLabelWidth(IEnumerable<string> labels, Font font);
public static int MeasureContentTop(Font font);              // GroupBox 標題帶高度，跟著字型走
public static int NaturalHeight(ValueKind kind, Font font);  // 控制項自然高度，不可寫死
public static int CtrlLeft(int labelWidth);
public static int LabelTop(int ctrlTop, int ctrlHeight);     // 與控制項共用中線
public static Size MeasureGroupBox(int labelWidth, int lastCtrlBottom);
```

`MeasureContentTop` 與 `NaturalHeight` 都是**建一個暫時控制項去量**，因為兩者都隨字型改變。
尤其 TextBox / ComboBox / NumericUpDown 會忽略外部指定的 `Height`，寫死數字只會讓腳本與畫面對不上。

### 5. `GenerationScript.cs`（新增）

Script 的 POCO，對應規格 4.2 的 JSON。純資料，無 UI 相依、無邏輯。

```csharp
public class GenerationScript
{
    public int SchemaVersion { get; set; }          // 見 A4：目前為 3
    public string Namespace { get; set; }
    public string BaseName { get; set; }
    public string SectionName { get; set; }
    public string SectionComment { get; set; }
    public string ControlClassName { get; set; }
    public string PresenterClassName { get; set; }
    public string SettingClassName { get; set; }
    public ScriptLayout Layout { get; set; }
    public List<ScriptField> Fields { get; set; }
}

public class ScriptLayout
{
    // 實作一律寫成 property
    public int Pad, LabelGap, CtrlWidth, LabelHeight, RowMargin, TopMargin;
    public int ContentTop;      // GroupBox 標題帶佔掉的高度
    public int LabelWidth;
    public string GroupBoxName { get; set; }
    public string GroupBoxText { get; set; }
    public int GroupBoxWidth { get; set; }
    public int GroupBoxHeight { get; set; }
}

public class ScriptField
{
    public string KeyName { get; set; }
    public string Kind { get; set; }                // "Text"/"Int"/"Bool"/"Enum"，存字串保持可讀
    public string PropertyName { get; set; }
    public string LabelName { get; set; }
    public string LabelText { get; set; }
    public string ControlName { get; set; }
    public string Comment { get; set; }
    public string Content { get; set; }
    public int? Min { get; set; }
    public int? Max { get; set; }
    public string EnumTypeName { get; set; }
    public List<ScriptEnumOption> Options { get; set; }
    public ScriptBounds LabelBounds { get; set; }
    public ScriptBounds ControlBounds { get; set; }
}

public class ScriptEnumOption { public string Value { get; set; } public string Member { get; set; } }
public class ScriptBounds { public int X, Y, Width, Height; }   // 實作寫成 property
```

`Kind` 存字串而非 enum：手改的人不必查 enum 的數字，且 `ValueKind` 是 `SectionModel` 那邊的型別，Script 不該相依它。Generator 內部用 `switch (field.Kind)` 比對字串（忽略大小寫）。

### 6. `ScriptSerializer.cs`（新增）

薄包裝，把 Newtonsoft 的設定集中一處。

- `ToJson(GenerationScript)` → `Formatting.Indented`、`NullValueHandling.Include`（規格要求 null 也要寫出來）
- `FromJson(string, out string error)` → 解析失敗回 `null` 並給訊息，**不讓 `JsonReaderException` 逸出**
- 讀寫檔一律 UTF-8（`new UTF8Encoding(false)`，不寫 BOM）

### 7. `ScriptBuilder.cs`（新增）

`SectionModel`（實為 dgv 當下內容）+ Namespace + BaseName → `GenerationScript`。

- `Build(SectionModel model, string ns, string baseName, Font labelFont)` → `GenerationScript`
- 這裡是**唯一**呼叫 `NamingHelper` / `LayoutMetrics` 的地方
- 逐 Field 推導：`PropertyName` / `LabelName` / `LabelText` / `ControlName` / `EnumTypeName` / `Options[].Member`
- 先算 `LabelWidth` 與 `ContentTop`，再**逐列往下堆**填 `ControlBounds`（高度取自然值）與 `LabelBounds`（對齊控制項中線），最後由末列底端反推 GroupBox 尺寸
- 非 Enum 的 `Options` / `EnumTypeName` 設 `null`；非 Int 的 `Min` / `Max` 設 `null`

### 8. `ScriptValidator.cs`（新增）

規格 4.4 那張清單。

- `Validate(GenerationScript script, out IList<string> errors)` → `bool`
- 識別字合法性用 `NamingHelper.IsValidIdentifier`
- 重名檢查用 `HashSet<string>`（`StringComparer.Ordinal`）
- 訊息帶得出是哪個 Field，例：`ERROR field 'type': Content 'foo' not in Options`

### 9. `GroupBoxRenderer.cs`（新增）

`GenerationScript` → `GroupBox` 控制項樹，給 Preview 用。**不碰 `SectionModel` / `LayoutMetrics` / `NamingHelper`。**

- `Build(GenerationScript script, ToolTip toolTip)` → `GroupBox`
- GroupBox 的 `Name` / `Text` / `Size` 取自 `script.Layout`，並設 `Location = (0,0)`、`Padding = 0`（與產出的 UserControl 一致）
- 依 `Field.Kind` 建 TextBox / NumericUpDown / CheckBox / ComboBox，`Name` = `ControlName`
- 每個控制項與 Label 的 `Bounds` 直接吃 `*Bounds`
- NumericUpDown 套用 `Min` / `Max`（`null` 時用 `int.MinValue` / `int.MaxValue`）
- ComboBox `DropDownStyle = DropDownList`，`Items` 來自 `Options[].Value`，選中 `Content`
- CheckBox `Text = ""`、`AutoSize = false`（否則會忽略腳本給的高度），`Checked` 由 `Content` 轉 bool
- Label 右對齊、`Text = LabelText`、掛 tooltip（兩行格式，`Comment` 空時只留第一行）

### 10. `CodeGenerator.cs`（新增）

`GenerationScript` → 三個檔的字串內容（`StringBuilder`）。**不碰 `SectionModel` / `LayoutMetrics` / `NamingHelper`。**

- `GenerateControl(GenerationScript)` → `{ControlClassName}.cs`
- `GenerateDesigner(GenerationScript)` → `{ControlClassName}.Designer.cs`
- `GeneratePresenter(GenerationScript)` → `{PresenterClassName}.cs`（enum + POCO + Presenter 三個類別同檔）
- Designer 的座標直接輸出 `*Bounds` 的數字，不呼叫任何公式
- GroupBox 輸出 `Location = (0,0)` 與 `Padding = 0`；`UserControl.Size` 直接等於 `GroupBoxWidth` × `GroupBoxHeight`
- **不要**輸出 `Label.AutoSize = false`：`Label.AutoSize` 預設就是 `false`，寫出來只會在第一次用 Designer 存檔時被洗掉
- Update/Get 方法照規格的 `Action` + 局部變數固定結構逐 Field 展開，方法名 `Update{PropertyName}Value` / `Get{PropertyName}Value`
- Enum 成員輸出 `Options[].Member`；`Content` 找對應的 `Value` 換成 `Member` 當初始值

### 11. `MainForm.Designer.cs`（修改）

- 重排 `tpConfig`：新增 `lblSection`、`lblNamespace`/`txtNamespace`、`lblBaseName`/`txtBaseName`、`lblComment`
- `dgvValueProperty` 設兩欄 `colProperty`（唯讀）/ `colValue`
- 新增 `ttKeyInfo`（`ToolTip` 元件，給 Preview 用）
- **新增 `tpScript` 分頁**（排在 `tpPreview` 之後）：`btnLoadScript`、`btnSaveScript`、`txtScript`（`Multiline`、`ReadOnly`、`ScrollBars = Both`、`WordWrap = false`、等寬字型如 `Consolas 9F`、`Dock = Fill`）

### 12. `MainForm.cs`（修改）

欄位：

```csharp
private SectionModel _model;            // Analysis 產出，餵 Config 分頁
private GenerationScript _script;       // 當下 Script，Generator 的唯一輸入
```

- `Log(string line)` — 依規格格式寫 `rtxLogBox`
- `BtnAnalysis_Click` — 呼叫 `IniAnalyzer`，填 Config 分頁，`txtNamespace` 預設 `CustomSetting`、`txtBaseName` 預設 `PascalCase(Section)`。**不動 `_script`**
- `lstKeyList.SelectedIndexChanged` — 刷新 `dgvValueProperty`（見 D2：現為八列，不適用的列改為隱藏）
- `dgvValueProperty.CellValidating` / `CellEndEdit` — 即時驗證、標紅、設 `ErrorText`、Log
- `BtnRendering_Click` — dgv 驗證 → `ScriptBuilder.Build` → `_script` → `txtScript` ← `ScriptSerializer.ToJson` → `tpPreview.Controls.Clear()` → `GroupBoxRenderer.Build(_script, ttKeyInfo)` → 切到 `tpPreview` → Log
- `BtnGenerator_Click` — `_script == null` 則擋下 → `ScriptValidator.Validate` → `FolderBrowserDialog` → 同名檔確認 → `CodeGenerator` 寫三檔 → Log
- `BtnLoadScript_Click` — `OpenFileDialog`（filter `Generation script (*.gbscript.json)|*.gbscript.json|JSON (*.json)|*.json`）→ `ScriptSerializer.FromJson` → `ScriptValidator.Validate` → 通過才寫入 `_script`、`txtScript`，並重畫 Preview → Log。失敗保留原 `_script`
- `BtnSaveScript_Click` — `_script == null` 則按鈕置灰；`SaveFileDialog` 預設檔名 `{BaseName}.gbscript.json` → 寫檔 → Log
- `_script` 變動時同步 `btnSaveScript.Enabled`

### 13. `GroupBoxGenerator.csproj`（修改）

- 為每個新增 .cs 加 `<Compile Include>`（共 10 個：SectionModel、IniAnalyzer、NamingHelper、LayoutMetrics、GenerationScript、ScriptSerializer、ScriptBuilder、ScriptValidator、GroupBoxRenderer、CodeGenerator）
- 加 `Newtonsoft.Json` 的 `<Reference>`（見步驟 0）
- 補 `<None Include="docs\implementation-plan.md" />`

---

## 驗證

### 建置

```powershell
& "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" GroupBoxGenerator.csproj /p:Configuration=Debug /v:minimal
```

須零錯誤零警告。

### 相依方向靜態檢查

```powershell
Select-String -Path CodeGenerator.cs,GroupBoxRenderer.cs -Pattern 'NamingHelper|LayoutMetrics|SectionModel|KeyModel|ValueKind' |
    Where-Object { $_.Line.Trim() -notmatch '^///?' }
```

須**零命中**。有命中就是 Script 不自足，回頭修。

> 過濾註解行是必要的：這兩個檔的類別註解本身就寫著「不得呼叫 NamingHelper / LayoutMetrics」，
> 不濾掉的話每次都會被自己的禁令字樣騙到。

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

逐項檢查（2026-11-09 起：Rendering 沒有按鈕、由 Analysis 自動觸發；Generator 改名 Export、在 Preview 分頁；
Load／Save Script 在 File 選單；Script 是 Config 分頁裡的子分頁）：

| # | 動作 | 預期 |
|---|---|---|
| 1 | 按 Analysis | `txtSectionName` = `General`；Log 出現 `WARN ignored section: Network`；`lstKeyList` 5 筆；Log 接著出現 `Rendering start` / `Rendering done`，停在 Config 分頁 |
| 2 | 點 `type` | `Type=Enum`、`Options=mock,real,sim`、`Content=mock`、`Description=連線型態 預設 mock`；Min/Max 兩列隱藏 |
| 3 | 點 `hostCallLogLevel` | `Type=Int`（值 `0` 不算 Bool）、Min/Max 可編輯、Options 那列隱藏 |
| 4 | 點 `enableTrace` | `Type=Bool` |
| 5 | 清空 `type` 的 Options 並離開 cell | 該格轉紅 + ErrorText；btnUpdate 變可用；按 Update 被擋下並 Log ERROR，`txtTextContent` 不變 |
| 6 | 切到 Preview | 看到 GroupBox；`type` 可下拉、`enableTrace` 是無文字 CheckBox、`hostCallLogLevel` 是 NumericUpDown |
| 7 | 切到 Config ▸ Script 子分頁 | `txtScript` 有完整 JSON、5 個 Field、每個都有 `*Bounds`；`type` 的 `Options` 是 `Value`/`Member` 成對；非 Enum 的 `Options` 是 `null` |
| 8 | hover `Type` 標籤 | 顯示兩行 tooltip（Key Name + Description） |
| 9 | hover `Recent Version` 標籤 | 只顯示一行（該 key 無註解） |
| 10 | 再按一次 Analysis | Preview 不疊圖；`txtScript` 內容一致 |
| 11 | 按 Export | 先跳確認視窗，列出三個檔名、`enum GeneralType`、Namespace、欄位數；按「確定」→ 選目錄 → 產出三檔 |
| 12 | 再按一次 Export 選同目錄 | 確認視窗之後跳覆寫確認 MessageBox |
| 13 | Export 確認視窗按「取消」 | 不開選目錄對話框，Log `Export cancelled` |
| 14 | 點 `hostCallLogLevel`，Type 下拉選 Enum，**不離開那一格** | 立刻：Min/Max 兩列消失、Options 列出現、Content 轉紅；游標仍在 Type |
| 15 | 承 14，Type 改選 Bool | Options 消失、Content 變成 True/False 下拉 |
| 16 | 承 15，Type 改選 Double | Min/Max 出現且為 `-Inf` / `Inf` |
| 17 | 剛啟動 | tbAnalysisResult、Analysis、Update 全部停用 |
| 18 | 貼入 ini | Analysis 可用；按下後 tbAnalysisResult 可用、Analysis 與 Update 停用 |
| 19 | 在 dgv 把某個 Content 改掉再改回原值 | 改掉時 Update 可用，改回後又停用 |
| 20 | 改 BaseName | Update 可用；按 Update → Script 的類別名換成新 BaseName、`txtTextContent` 換成反寫結果、兩顆按鈕都停用 |
| 21 | dgv 有未 Update 的修改，改一下 `txtTextContent` 再按 Analysis | 跳「要放棄這些修改嗎」；按「否」→ Log `Analysis cancelled (pending changes kept)`，dgv 不變 |
| 22 | 承 21 按「是」 | 重新 Analysis，dgv 回到 ini 的內容 |

### Script 中間層專項

| # | 動作 | 預期 |
|---|---|---|
| S1 | File ▸ Save Script | 產出 `General.gbscript.json`，用編輯器打開可讀 |
| S2 | 關掉程式重開，直接 File ▸ Load Script 選 S1 的檔 | 載入成功、`txtScript` 有內容、Preview 畫得出來；**完全沒按過 Analysis** |
| S3 | 承 S2 直接按 Export | 正常產出三檔，內容與 S1 那次相同 |
| S4 | 外部把 `LabelText` 從 `Type` 改成 `Connection Mode`，Load | Preview 的標籤變了；產出的 Designer 也是新文字 |
| S5 | 外部把 `ControlName` 從 `cmbType` 改成 `cmbConnMode`，Load 後 Export | 產出的 Designer 與 Update/Get 方法都用新名字，可編譯 |
| S6 | 外部把 `Layout.CtrlWidth` 與所有 `ControlBounds.Width` 改成 240，Load | Preview 變寬；產出的 Designer 也變寬 |
| S7 | 外部把 `Options[0].Member` 從 `Mock` 改成 `MockMode`，Load 後 Export | enum 成員是 `MockMode`，Preview 下拉仍顯示 `mock` |
| S8 | 外部把 `ControlName` 兩個 Field 改成相同，Load | 擋下、Log ERROR 指出重名、保留原本的 Script |
| S9 | 外部把 `PropertyName` 改成 `1abc`，Load | 擋下、Log ERROR 指出非法識別字 |
| S10 | 外部把 `SchemaVersion` 改成別的數字，Load | 擋下、Log ERROR |
| S11 | 外部把 JSON 弄壞（少一個 `}`），Load | 擋下、Log ERROR 帶解析訊息、**不當掉** |
| S12 | Load 一份與 Config 分頁不同的 Script 後按 Export | 照 Script 產碼，**不出現任何不一致警告** |
| S13 | 啟動後尚無 Script 時打開 File 選單 | `Save Script` 置灰 |

### 產出物回檢

把產出的三個檔拖進空白 WinForms 測試專案，確認：

- 可編譯，零警告
- Visual Studio Designer 能開啟 `GeneralSettingControl` 並正常顯示版面
- Designer 顯示的版面與 Preview 分頁看到的一致
- `ctrl.Presenter.Pull()` 後 `ctrl.Presenter.Setting` 取得的值正確
- 從背景執行緒呼叫 `ctrl.UpdateTypeValue(...)` 不會拋 `InvalidOperationException`

---

## 待辦追蹤

- [x] 步驟 0：`Newtonsoft.Json` 進 `packages\` + csproj + packages.config
- [x] 步驟 1–4：SectionModel / IniAnalyzer / NamingHelper / LayoutMetrics
- [x] 步驟 5–8：GenerationScript / ScriptSerializer / ScriptBuilder / ScriptValidator
- [x] 步驟 9–10：GroupBoxRenderer / CodeGenerator（吃 Script）
- [x] 步驟 11：`MainForm.Designer.cs` 重排 tpConfig + 新增 tpScript
- [x] 步驟 12：`MainForm.cs` 五個 handler
- [x] 步驟 13：csproj
- [x] 驗證：建置（零錯誤零警告）
- [x] 驗證：相依方向靜態檢查（零命中）
- [x] 驗證：管線端對端（Analysis → Script → Preview → 三檔，33 項自動檢查全過）
- [x] 驗證：產出物回檢（產出碼以 `/warnaserror` 編譯過，Pull/Push 與跨執行緒 Update/Get 共 18 項全過）
- [ ] 驗證：手動端對端 22 項（需人工點按；自動測試已覆蓋第 1–10 項的等價檢查，第 14–20 項已用模擬點按的腳本驗過，**第 11–13 項的 Export 確認視窗／`FolderSelectDialog`／覆寫確認、第 21–22 項的 Analysis 確認視窗未測**）
- [ ] 驗證：Script 專項 S1–S13（自動測試已覆蓋 S2、S3、S8、S9 的等價檢查，**S1、S4–S7、S10–S13 的檔案對話框與選單路徑未測**）
- [ ] 驗證：Visual Studio Designer 能開啟產出的 `GeneralSettingControl` 並正常顯示版面（需開 IDE）

### 未以自動化覆蓋的部分

以下三處都牽涉互動式對話框或 IDE，只能人工驗：

1. **Export 的確認視窗、`FolderSelectDialog` 與覆寫確認**（手動第 11–13 項）
2. **Load / Save Script 的檔案對話框**（S1、S4–S7、S10–S12）
   —— 其中 Script 被拒絕的邏輯已由自動測試驗過（S8/S9 的等價檢查），未驗的只有「經由對話框選檔」這一段。
3. **Visual Studio Designer 開啟產出的 UserControl**
   —— 產出碼已確認可用 `csc /warnaserror` 編譯、且執行期版面與 Preview 一致（GroupBox 314x176、10 個子控制項），但 Designer 能否正常解析 `InitializeComponent` 只能開 IDE 確認。

---

## 修訂 2026-08-24：ToPlain / Double / 適用性 / Copy

本輪五項需求彼此咬合，不能各做各的：

- 註解結構的「Option 只有 Enum 才寫」「Min/Max 不是預設值才寫」與 dgv「Type 切換時個別顯示」是**同一張適用性表**，必須集中一處（步驟 B）。
- Double 是新型別，會同時打到推斷、dgv、Script schema、Renderer、產碼（步驟 A）。
- 註解結構把 `Name` 拉成獨立欄位，會改變 `LabelText` 的來源（步驟 C）。

### 定案決策

| 議題 | 決定 |
|---|---|
| 註解結構欄位 | `Name` / `Description` / `Type` / `Option`(含子項) / `Min` / `Max`。**沒有 `Comment`** |
| round-trip | Analysis 優先解析結構化註解；解析不到才退回既有的值推斷 |
| `; Name:` 語意 | Label 顯示名，覆寫 `LabelText`；dgv 多一列可編輯的 `Name` |
| Option 子項說明 | 只存 `KeyModel.OptionDescriptions`，供 ToPlain 原樣寫回。**不進 Script、不影響產碼** |
| ToPlain 輸出位置 | 新增 `tpPlain` 分頁，唯讀 `txtPlain` |
| Type 切換 | `row.Visible = false` 真隱藏（取代原本的置灰） |
| Analysis 後 | 自動跑一次 Rendering，但**留在 Config 分頁**（手按 Rendering 才跳 Preview） |
| Double 無界值 | model 內用 `±Infinity`；寫進 Script 轉成 `null`（JSON 沒有 Infinity 字面值） |
| Script schema | `Comment`→`Description`、`Min/Max`→`double?`、新增 `DecimalPlaces`、**SchemaVersion 3** |

### A. Double 型別

- **A1** `SectionModel.cs`：`ValueKind` 加 `Double`；`KeyModel` 的 `Comment` 改名 `Description`、`Min`/`Max` 由 `int` 改 `double`、新增 `Name` 與 `OptionDescriptions`。
- **A2** `IniAnalyzer.cs`：推斷序改 `Enum → Bool → Int → Double → Text`（`double.TryParse` 走 `InvariantCulture`）；`Name` 預設填拆詞後的顯示名。
- **A3** `NamingHelper.PrefixOf`：`Double → "nud"`。
- **A4** `GenerationScript.cs`：`ScriptKind` 加 `Double`；`ScriptField.Description`、`double? Min/Max`、`int DecimalPlaces`；`CurrentSchemaVersion = 3`。
- **A5** `LayoutMetrics.NaturalHeight`：`Double → NumericUpDown`。
- **A6** `ScriptBuilder`：`LabelText` 取 `key.Name`（空則退回拆詞）；`±Infinity` 轉 `null`；Double 依 Content 的小數位算 `DecimalPlaces`。
- **A7** `GroupBoxRenderer` / `ScriptValidator` / `CodeGenerator` 補 Double 分支。產碼型別 `double`，控制項仍是 NumericUpDown，因此 `nudX.Value = (decimal)value` 與 `(double)nudX.Value` 要顯式轉換；Designer 多輸出 `DecimalPlaces` 與 `Increment`；`±Inf` 夾到 `decimal.MinValue/MaxValue`（decimal 沒有無限大）。

### B. 適用性表集中化

- **B1** 新增 `KindRules.cs`：`UsesOptions` / `UsesRange` / `DefaultMin` / `DefaultMax` / `IsDefaultMin` / `IsDefaultMax` / `FormatBound` / `TryParseBound` / `DecimalPlacesOf`。
- **B2** 三個消費者統一改用它：dgv 列可見性、`IniCommentFormat.Emit` 的區塊取捨、`ValidateCell` 的範圍檢查。

### C. ini 註解結構（round-trip）

- **C1** 新增 `IniCommentFormat.cs`
  - `TryParse(IEnumerable<string> rawComments, KeyModel target)` → `bool`
  - `Emit(KeyModel key)` → `IEnumerable<string>`
  - 判定為結構化的條件：清掉 `;` 後**第一行非空行**是 `Name:`。
  - 標頭 = 六個關鍵字之一加冒號；其餘行是上一個標頭的續行。
  - `Type:` 認不得 → 該欄位退回值推斷（不擋流程）。
- **C2** `IniAnalyzer.BuildKey` 先試 `TryParse`，失敗才走既有推斷（`{a|b|c}` regex 那條路完整保留）。
- **C3** 新增 `IniWriter.cs`：`Write(SectionModel)` → ini 文字。Section 註解在 `[Name]` 之前，每個 key 前面接 `IniCommentFormat.Emit`，key 之間空一行。

輸出條件：`Name` / `Type` 一律寫；`Description` 非空才寫；`Option` 只在 Enum；`Min`/`Max` 只在 `UsesRange` 且不等於該型別的預設值。

### D. UI 接線

- **D1** `MainForm.Designer.cs`：`flowLayoutPanel1` 加 `btnToPlain`；`flowLayoutPanel2` 加 `btnCopy`；`tbAnalysisResult` 加第四個分頁 `tpPlain`（唯讀 `txtPlain`，等寬字型）；新增 `ttCopied`（`IsBalloon = true`，不可直接改 `ttKeyInfo`，那會連帶影響 Label 的 tooltip）。
- **D2** `MainForm.cs`：`PropertyRow` 改成八列 `KeyName / Name / Type / Options / Min / Max / Content / Description`；`ApplyRowAvailability` → `ApplyRowVisibility`；切 Type 時把 Min/Max 重設為新型別的預設值。
- **D3** `BtnToPlain_Click`：`_model == null` 擋下 → `IniWriter.Write` → 填 `txtPlain` → 切到 `tpPlain` → Log。
- **D4** `BtnRendering_Click` 抽成 `RunRendering(bool switchTab)`；`BtnAnalysis_Click` 尾端呼叫 `RunRendering(false)`。

### E. Copy 到 Visual Studio 設計工具

- **E1** 新增 `ClipboardExporter.cs`：把控制項掛進一個 `System.ComponentModel.Container`（`Add(component, name)` 會建出帶 `Name` 的 `ISite`，否則序列化時名字會掉），再用 `CodeDomComponentSerializationService` 產 `SerializationStore`，`Save` 成位元組後以剪貼簿格式 `CF_DESIGNERCOMPONENTS_V2` 放上剪貼簿。需新增 `System.Design` 參考。
- **E2** `BtnCopy_Click`：從 `_script` 經 `GroupBoxRenderer.Build` 建一棵離線控制項樹再序列化（維持「Script 是唯一真相」，不去撈 Preview 分頁上那個活實例），成功後 `ttCopied.Show("已複製", btnCopy, 1500)`。
- **E3** 可驗證的部分：序列化→反序列化的 round-trip（名稱、座標、子控制項數量）可自動驗；**能否貼進 VS 設計工具畫面只能人工確認**，因為那取決於 VS 端的反序列化實作，非公開契約。

### F. 文件與測試

- **F1** `requirement.md`：新增「ini 註解結構」「ToPlain」「Copy」三節；§2 加 Double；§3 屬性表加 `Name`/`Description` 兩列並改成隱藏；§4.2 JSON 範例與 §4.4 驗證條目更新；決策附錄補本輪各條。
- **F2** 本檔（步驟 A–F 與待辦追蹤）。
- **F3** 測試：既有 `station` / `gentest` / `uitest` 三組需同步改（SchemaVersion、欄位改名、新按鈕與新分頁、列隱藏）；新增「結構化註解 round-trip」與「`Voltage_PA_min=3.14` 推成 Double 且 `DecimalPlaces = 2`」兩組案例。

### 本輪驗證

```powershell
# 建置（須零錯零警告）
& "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" GroupBoxGenerator.csproj /p:Configuration=Debug /v:minimal

# 相依方向（須零命中）
Select-String -Path CodeGenerator.cs,GroupBoxRenderer.cs -Pattern 'NamingHelper|LayoutMetrics|SectionModel|KeyModel|ValueKind|KindRules' |
    Where-Object { $_.Line.Trim() -notmatch '^///?' }
```

`IniAnalyzer` 是 `NamingHelper` 的**新增合法使用者**（只用 `ToDisplayText` 填 `Name` 預設值）。硬性規則不變：受管制的仍然只有 `CodeGenerator.cs` 與 `GroupBoxRenderer.cs`。

### 本輪待辦

- [x] A：Double 型別（A1–A7）
- [x] B：`KindRules` 與三個消費者
- [x] C：`IniCommentFormat` + `IniWriter` + Analysis round-trip
- [x] D：UI（btnToPlain / btnCopy / Plain 分頁 / 八列屬性表 / 自動 Rendering）
- [x] E：`ClipboardExporter` + 序列化來回自動驗
- [x] F：文件與測試更新
- [ ] 人工：Copy 出來的內容確實能貼進 VS WinForm 設計工具畫面

### 本輪驗證結果

| 項目 | 結果 |
|---|---|
| 建置 | 零錯誤零警告 |
| 相依方向靜態檢查 | 零命中 |
| `station`（版面對照手改檔） | 21 / 21 |
| `gentest`（產出物行為） | 18 / 18 |
| `uitest`（UI 端對端，含自動 Rendering 與 ToPlain round-trip） | 51 / 51 |
| `round2`（註解結構 / Double / KindRules / 產碼 / 剪貼簿） | 79 / 79 |
| `enumswitch`（Text → Enum 手動改型別的完整流程） | 25 / 25 |

`enumswitch` 對應的是「ini 註解不完整、被推成 Text，但實際上是 Enum」這個真實情境：
手動把 Type 改成 Enum → 填 Options → 選 Content → Rendering。這條路原本會在
「Content 是空下拉」加上「`CellValidating` 設了 `e.Cancel`」的組合下把 UI 鎖死。

`round2` 裡有兩條值得特別記的檢查：

1. **ToPlain 穩定性**：`ToPlain → Analysis → ToPlain` 的兩次產物逐字相同。
2. **剪貼簿來回**：序列化後再反序列化，名稱、座標、尺寸、文字、父子階層、ComboBox 候選項目、
   NumericUpDown 的小數位與範圍全數還原。

### E 的實作曲折（留著避免重踩）

`CodeDomComponentSerializationService` 不能照 API 表面那樣直接用：

1. **無參數建構會 NRE**。`CodeDomSerializationStore.Close()` 沒對 provider 做 null 檢查。
   塞一個永遠回傳 `null` 的 `IServiceProvider` 就能跑完——它問的
   `IDesignerHost` / `ITypeResolutionService` / `IEventBindingService` 拿到 `null` 都有退路。
2. **但那樣序列化出來是空殼**。實測 5,467 bytes，還原後座標、尺寸、文字全是預設值：
   屬性是靠設計工具主機的變更通知累積的，沒有主機就沒有屬性。
3. **正解是開一個離線 `DesignSurface`**：`BeginLoad(typeof(UserControl))` →
   `IDesignerHost.CreateComponent` 建元件 → 用 `TypeDescriptor` 設屬性 →
   `new CodeDomComponentSerializationService(surface)` 序列化。同一組資料變成 19,159 bytes，
   全部屬性都在。
4. `DesignSurface` **不會**自己登記 `ComponentSerializationService`（那是 CodeDom 載入器的事），
   `surface.GetService(typeof(ComponentSerializationService))` 回傳 `null`，要自己 new。
5. 測試用的還原函式必須把檢查做在 `using (surface)` **裡面**再回傳字串：
   元件屬於那個主機，主機一 Dispose 就全空了。

---

## 修訂 2026-08-28：Anchor / 選資料夾對話框 / 圖示（步驟 G）

- **G1** `GroupBoxRenderer.BuildControl`：輸入控制項設 `Anchor = Top | Left | Right`，**在 `Location`/`Size` 之後**設。Label 不設。
- **G2** `CodeGenerator.GenerateDesigner`：GroupBox 加 `Dock = Fill`；每個輸入控制項區段開頭輸出 `Anchor`（VS 慣例的位置，整段在 `SuspendLayout` 內）。
- **G3** `ClipboardExporter.CopiedProperties`：白名單最後加 `Anchor`（排在 `Location`/`Size` 之後）。
- **G4** 新增 `FolderSelectDialog.cs`（`IFileOpenDialog` + `FOS_PICKFOLDERS | FOS_FORCEFILESYSTEM`），取代產碼時的 `FolderBrowserDialog`。
- **G5** 新增 `Resources\GroupBoxGenerator.ico`（Win95 像素風），csproj 設 `ApplicationIcon`；像素規格 `GroupBoxGenerator.spec.txt` 與預覽圖放在同目錄，之後可重產。
- **G6** `MainForm`：視窗標題改 `GroupBox Generator`；`txtTextContent` 改 Consolas；Analysis 失敗時 `txtTextContent` 轉 `LightPink`。
- **G7** 新增 `docs\IniComment.md`：給寫 ini 的人看的註解規範，不談程式實作。

---

## 修訂 2026-11-09：UI 重排 / Export 確認 / Type 立即生效 / 單一 exe（步驟 H）

### H1. UI 重排（`MainForm.Designer.cs`）

| 項目 | 之前 | 之後 |
|---|---|---|
| Rendering | `btnRendering`（`pnlResultTools`） | **拿掉**，只由 Analysis 尾端的 `RunRendering(false)` 觸發 |
| 產碼 | `btnGenerator`（`pnlResultTools`） | `btnExport`，在 `tlpPreviewBody` 第 0 列右欄（`flowLayoutPanel2`，靠右） |
| ToPlain | `pnlSourceTools`（與 Analysis 並排） | `tpConfig` 底部（`flowLayoutPanel1`，靠右） |
| Load／Save Script | `pnlScriptTools` 上的兩顆按鈕 | 主選單 `File` ▸ `tsmiLoadScript` / `tsmiSaveScript` |
| Script 分頁 | `tbAnalysisResult` 的第三個分頁 | `tpConfig` 內 `tabControl1` 的第二個子分頁（第一個是 `tpEditor`） |
| `tlpSource` | 兩欄（分頁｜右側工具列） | 兩列（上方 35px 工具列｜下方分頁） |
| `tlpResult` / `pnlResultTools` / `pnlScriptTools` | 存在 | 拆除 |

`MainForm.cs` 隨之更名：`BtnGenerator_Click` → `BtnExport_Click`（Log 字樣 `Generator ...` → `Export ...`）、
`BtnLoadScript_Click` / `BtnSaveScript_Click` → `TsmiLoadScript_Click` / `TsmiSaveScript_Click`、
`btnSaveScript.Enabled` → `tsmiSaveScript.Enabled`（Designer 內初始值 `false`）。

> **遺留**（後續處理見步驟 I）：
> - `BtnRendering_Click`、空的 `BtnLoadScript_Click` / `BtnSaveScript_Click` 仍在 `MainForm.cs`，沒有掛到任何控制項。
> - 四個 VS 預設名 `tableLayoutPanel1` / `tabControl1` / `flowLayoutPanel1` / `flowLayoutPanel2` 違反規格第 8 節的命名規則。
> - 沒有 Rendering 按鈕之後，Analysis 後在 dgv 上的修改進不了 Script（見規格「管線總覽」的已知缺口）。

### H2. Export 前確認（`MainForm.ConfirmExport`）

`BtnExport_Click`：Script 驗證通過之後、開 `FolderSelectDialog` 之前，跳 `MessageBox`（`OKCancel`、Information）列出：

- 三個檔名（`CodeGenerator.ControlFileName` / `DesignerFileName` / `PresenterFileName`）與各檔內容摘要
- Presenter 檔內的 enum 型別（有 Enum 欄位才列）、`SettingClassName`、`PresenterClassName`
- `Namespace`、欄位數

按「取消」→ Log `Export cancelled`，不開選目錄對話框。內容全部取自 Script，不碰 dgv。

`BtnExport_Click` 與 `BtnCopy_Click` 的「尚無 Script」訊息改成 `press Analysis or load a script first`（Rendering 已經沒有按鈕可按）。

### H3. Type 切換立即生效（`MainForm.cs` + Designer 事件）

**症狀**：在 dgv 把 Type 從 Int 改成 Enum，Min/Max 兩列還在、Options 列沒出現。

**原因**（兩層）：

1. `DataGridViewComboBoxCell` 要等游標離開那一格才提交，選完當下 `CellEndEdit` 根本還沒觸發。
2. 離開那一格時 `CellEndEdit` 才觸發，而 `ApplyRowVisibility` 在裡面設 `CurrentCell`——這是
   `SetCurrentCellAddressCore` 的重入呼叫，必擲 `InvalidOperationException`；外層的 `catch {}` 把它吞掉，
   於是三列的 `Visible` 一行都沒執行到。（該方法的註解自己就寫著「不該用 catch 吞掉」。）

**修法**：

- Designer 新掛 `CurrentCellDirtyStateChanged` 與 `CellValueChanged`。
- `DgvValueProperty_CurrentCellDirtyStateChanged`：目前 cell 是下拉且 dirty 時立刻 `CommitEdit`。
- `DgvValueProperty_CellValueChanged`：只處理 Type 列；型別真的變了才寫回 `Kind`、重設 `Min`/`Max`，再 `QueueRefreshRows`。
  Type 的處理從 `CellEndEdit` 移除（否則會做兩次）。
- `QueueRefreshRows`：`BeginInvoke` 把 `RefreshRows` 延到目前的 dgv 事件結束之後。`CellEndEdit` 的 Options 分支也改走這條。
- `RefreshRows`：執行時若選取的 Key 已經換了就不做事；整段包在 `WithParkedCurrentCell` 裡；換成 Bool 時把 Content 同步回 model。
- `WithParkedCurrentCell`：`EndEdit` → 游標停到 KeyName 標頭格 → 執行（換 cell、隱藏列）→ 原位仍可見就放回去。
  `LstKeyList_SelectedIndexChanged` 填表時也走它。`ApplyRowVisibility` 拿掉 try/catch，只剩三行 `SetRowVisible`。

### H4. 單一 exe（Costura）

- `packages.config` 加 `Fody 6.9.3`、`Costura.Fody 6.2.0`；csproj 加對應的 props／targets import 與 `EnsureNuGetPackageBuildImports` 檢查。
- 新增 `FodyWeavers.xml`（`<Costura />`）與 `FodyWeavers.xsd`。
- csproj 設 `AllowedReferenceRelatedFileExtensions = .pdb`：參考 DLL 已內嵌，不再把它們的 XML 文件檔複製到輸出目錄。

### H5. 文件

- `requirement.md`：第 0、1、3、4.1、4.3、4.4、5、6、7、8、9、10 節與決策附錄（含 2026-08-28 的 Anchor 補記）。
- 本檔：手動端對端表改成新 UI 的名稱，加 13–16 項與 S13；步驟 G、H。
- `IniComment.md`：補「`Inf` 系列字樣大小寫須完全相同」。

### 本輪驗證

```powershell
# 建置（須零錯零警告）
& "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" GroupBoxGenerator.csproj /p:Configuration=Debug /v:minimal

# 相依方向（須零命中）——ClipboardExporter 也只讀 Script，一併納入
Select-String -Path CodeGenerator.cs,GroupBoxRenderer.cs,ClipboardExporter.cs -Pattern 'NamingHelper|LayoutMetrics|SectionModel|KeyModel|ValueKind|KindRules' |
    Where-Object { $_.Line.Trim() -notmatch '^///?' }
```

| 項目 | 結果 |
|---|---|
| 建置 | 零錯誤零警告 |
| 相依方向靜態檢查（三檔） | 零命中 |
| Type 切換模擬（Windows PowerShell 5.1 載入 exe，`BeginEdit` → 改下拉 → 不離開 cell → 處理訊息） | Int→Enum→Bool→Double→Text 每一步的可見列、Min/Max、Content cell 型別都正確；游標留在 Type 列 |
| Options 填 `1,2,3` 後點 Content | Content 換成下拉、原值 `False` 不在清單內所以轉紅；游標停在 Content |
| 切到別的 Key 再切回來 | 狀態保留 |

> 模擬腳本用 `Application.DoEvents()` 處理 `BeginInvoke` 排入的訊息，迴圈之間要稍微 `Sleep`，
> 否則偶爾會在重建執行前就讀狀態。實際程式有完整的訊息迴圈，不受影響。

### 本輪待辦

- [x] H1–H4 實作、建置、相依檢查
- [x] H3 Type 切換模擬驗證
- [ ] 人工：Export 確認視窗的文字與排版（手動第 11–13 項）
- [x] 決定：Rendering 的手動觸發 → 由 Update 承接（步驟 I1）
- [x] 改名：四個 VS 預設名（步驟 I2）
- [x] 清掉 `BtnRendering_Click`
- [x] 清掉沒掛事件的空 handler `BtnLoadScript_Click` / `BtnSaveScript_Click`

---

## 修訂 2026-11-09（二）：Update / 依內容啟用 / 改名（步驟 I）

### I1. ToPlain → Update（使用者改）

- 拿掉 `tbSource` / `tpIni` / `tpPlain` / `txtPlain`；`txtTextContent` 直接放在 `tlpSource` 第 1 列。
- `btnToPlain` → `btnUpdate`（`BtnUpdateContent_Click`）：反寫結果放回 `txtTextContent`，再跑 Rendering。
  這補上了 H1 留下的缺口——dgv 的修改現在有路進 Script。
- `BtnRendering_Click` 刪除。
- `IniWriter`：`key=value` 改成 `key = value`。

### I2. 預設名改名（`MainForm.Designer.cs`）

| 之前 | 之後 |
|---|---|
| `tableLayoutPanel1` | `tlpConfigPage` |
| `tabControl1` | `tbConfigView` |
| `flowLayoutPanel1` | `pnlConfigTools` |
| `flowLayoutPanel2` | `pnlExportTools` |

欄位名與 `Name` 字串一起改，`MainForm.cs` 沒有引用這四個名字。

> 用 Git Bash 的 `sed -i` 改 Designer 會把 CRLF 轉成 LF（`file` 看得出來，`grep -c $'\r'` 反而會誤報）。
> 改完要確認換行，必要時轉回 CRLF。

### I3. 按鈕依內容啟用（`MainForm.cs` + Designer 事件）

規格見 `requirement.md` 第 11 節。實作：

- **欄位**：`_analyzedText`（上一次 Analysis／Update 的 `txtTextContent`）、`_baselineIni`（`IniWriter.Write(_model)`）、
  `_baselineNamespace`、`_baselineBaseName`。
- **`UpdateCommandState()`**：`tbAnalysisResult.Enabled = _model != null || _script != null`；
  `btnAnalysis.Enabled = txtTextContent.Text != _analyzedText`；`btnUpdate.Enabled = HasPendingChanges()`。
- **`HasPendingChanges()`**：有 model，且反寫文字／Namespace／BaseName 任一與基準不同。
- **`ResetChangeBaseline()`**：Analysis 結束（成功或失敗）、Update 成功時呼叫。
- **呼叫點**：建構子、`ChangeTracking_TextChanged`（Designer 掛在 `txtTextContent` / `txtNamespace` / `txtBaseName`）、
  `CellValueChanged`、`CellEndEdit`、`RefreshRows` 結束、Analysis、Update、`SetScript`。
- **`CellValueChanged` 擴充**：除了 Type，Content 也在這裡寫回 model，下拉一選 btnUpdate 就亮。
- **`RunRendering` 改回傳 `bool`**：Update 先 Rendering，成功才反寫 `txtTextContent` 並重設基準；失敗 Log `Update aborted`，什麼都不動。
- **Analysis 前確認**：`HasPendingChanges()` 為真時跳 YesNo；否 → Log `Analysis cancelled (pending changes kept)`。
- **Analysis 失敗清掉 Script**：`SetScript(null)` + `RenderPreview()`，`tbAnalysisResult` 隨之停用。
- Log 字樣 `ToPlain start/done` 改為 `Update start/done`。

### 本輪驗證

| 項目 | 結果 |
|---|---|
| 建置 | 零錯誤零警告 |
| 按鈕狀態模擬（Windows PowerShell 5.1 載入 exe，15 個步驟） | 全部符合第 11 節的狀態表，含：改回原值即停用、紅格擋下 Update 但按鈕仍可用、改 BaseName 也算、Update 後 `txtTextContent` 含 `retry = 7` 且 Script 的 Content 為 `7`、Analysis 失敗後 Script 為 `null`、Preview 與 `txtScript` 清空、Save Script 置灰、分頁停用 |

### 本輪待辦

- [x] I1–I3 實作、建置、模擬驗證
- [ ] 人工：Analysis 前的確認視窗（手動第 21–22 項；`MessageBox` 是 modal，模擬腳本沒有涵蓋）
- [x] 清掉沒掛事件的空 handler `BtnLoadScript_Click` / `BtnSaveScript_Click`
