# GroupBoxGenerator 實作說明

> 功能規格見 [requirement.md](requirement.md)。本檔說明程式怎麼組成、各模組的職責與規則，以及怎麼建置與驗證。
> 新開對話時，請先讀這兩份檔案再動工。

---

## 專案組成

| 項目 | 內容 |
|---|---|
| 目標框架 | .NET Framework 4.8 / WinForms / C# 7.3 |
| `packages.config` | `ini-parser 2.5.2`、`Newtonsoft.Json 13.0.3`、`Fody 6.9.3`、`Costura.Fody 6.2.0` |
| 其他參考 | `System.Design`（Copy 到設計工具用） |
| 單一 exe | `FodyWeavers.xml` 只開 `<Costura />`，建置時把 `INIFileParser.dll`、`Newtonsoft.Json.dll` 內嵌進 exe；csproj 設 `AllowedReferenceRelatedFileExtensions = .pdb`，輸出目錄不帶參考組件的 XML 文件檔 |
| 圖示 | `Resources\GroupBoxGenerator.ico`（csproj `ApplicationIcon`）；像素規格 `GroupBoxGenerator.spec.txt` 與預覽圖放在同目錄，可據以重產 |
| 文件 | `docs\requirement.md`、`docs\implementation-plan.md`、`docs\IniComment.md`（給寫 ini 的人看的註解規範，不談程式實作） |
| `DemoControl` | 空白的 UserControl，不屬於產生管線 |

原始檔一律 **CRLF + UTF-8**。Git Bash 的 `sed -i` 會把 CRLF 轉成 LF，改檔請用編輯工具或 PowerShell，改完確認換行。

---

## 資料流與相依方向

```
                       ┌──────────── IniWriter ◀────────────────┐（Update 反寫）
                       ▼                                         │
ini 文字 ──IniAnalyzer──▶ SectionModel ──┐                       │
          （IniCommentFormat）            ├──▶ ScriptBuilder ──▶ GenerationScript ──┬──▶ GroupBoxRenderer ──▶ Preview
Config 分頁（Namespace／BaseName）───────┘        ▲                                 ├──▶ CodeGenerator    ──▶ 四個 .cs
                                                  │                                 └──▶ ClipboardExporter ──▶ 剪貼簿
                                   NamingHelper／LayoutMetrics／KindRules
                                   （產 Script 這一步才用）
```

**硬性規則**：`CodeGenerator.cs`、`GroupBoxRenderer.cs`、`ClipboardExporter.cs` 只讀 Script，
**不得**引用 `NamingHelper` / `LayoutMetrics` / `KindRules` / `SectionModel` / `KeyModel` / `ValueKind`。
違反就代表 Script 不自足。檢查方式見「驗證 ▸ 相依方向靜態檢查」。

`NamingHelper` 的其他合法使用者：`IniAnalyzer`（`ToDisplayText` 填 `Name` 預設值）、`MainForm`（`ToSafeIdentifier` 填 `BaseName` 預設值、
`IsValidIdentifier` 檢查 `BaseName`）、`ScriptValidator`（`IsValidIdentifier`）。

---

## 模組

### `SectionModel.cs`

純資料，無 UI 相依。只服務「ini ↔ Config 分頁 → Script」這一段，Script 之後不再出現。

- `ValueKind`：`Text` / `Int` / `Double` / `Bool` / `Enum`
- `KeyModel`：`KeyName`、`Name`、`Kind`、`RawValue`、`Content`、`Options`、`OptionDescriptions`、`Min`／`Max`（`double`，無界為 `±Infinity`）、
  `Description`、`Visible`（建構子預設 `true`）、`ReadOnly`（建構子預設 `false`）
- `SectionModel`：`Name`、`Comment`、`Keys`

### `IniAnalyzer.cs`

`Parse(string iniText, out IList<string> warnings)` → `SectionModel`；解析不出任何 Section 時回傳 `null`。

- `IniDataParser`（`ThrowExceptionsOnError = false`、`SkipInvalidLines = true`），解析錯誤逐條進 `warnings`。
- 只取第一個 Section，其餘各記一筆 `WARN ignored section: {name}`。
- Section 註解：去 `;` 前綴、trim、略過空行，以 `\r\n` 併接。
- 每個 Key 先交給 `IniCommentFormat.Parse`；不是結構化註解才走無結構路徑：整段當 `Description`，`{a|b|c}` regex 抽候選並從說明中移除。
- `Type` 沒指定時推斷，順序 Enum → Bool → Int → Double → Text（Bool 只認 true/false/yes/no；Double 用 `InvariantCulture`）。
- `Min`/`Max` 沒指定時套 `KindRules.DefaultMin/Max`；`Name` 空白時填 `NamingHelper.ToDisplayText(KeyName)`。

### `IniCommentFormat.cs`

ini 註解結構的雙向轉換，格式見規格第 1 節。

- `Parse(IEnumerable<string> rawComments, KeyModel target)` → `IniCommentParseResult`（`Structured`、`KindSpecified`、`MinSpecified`、`MaxSpecified`），
  呼叫端靠這些旗標決定哪些欄位還要推斷。
- 結構化的判定：去掉 `;` 後第一行非空行是 `Name:`。標頭為八個關鍵字之一加冒號（忽略大小寫），其餘行是上一個標頭的續行。
- `Visible:`／`ReadOnly:` 用 `ScriptValidator.TryParseBool` 讀第一行，讀不出來＝沒寫。
- `Emit(KeyModel key)` → 註解行。輸出條件：`Name`／`Type` 一律寫；`Description` 非空才寫（多行逐行輸出）；`Option` 只在 Enum；
  `Min`/`Max` 只在 `UsesRange` 且不是無界慣例值；`Visible` 只在 `false` 時寫，`ReadOnly` 只在 `true` 時寫。

### `IniWriter.cs`

`Write(SectionModel)` → ini 文字。Section 註解逐行寫在 `[Name]` 之前；每個 Key 前接 `IniCommentFormat.Emit`，`key = value`，Key 之間空一行。
`MainForm` 也拿它的產物當「有沒有修改」的比較基準。

### `KindRules.cs`

型別適用性與數值邊界的唯一出處。屬性表的列可見性、`IniCommentFormat.Emit` 的區塊取捨、屬性表的範圍驗證都問它。

`UsesOptions` / `UsesRange` / `UsesDecimals` / `DefaultMin` / `DefaultMax` / `IsDefaultMin` / `IsDefaultMax` /
`FormatBound` / `TryParseBound`（認 `-Inf`／`Inf` 等字樣）/ `DecimalPlacesOf`（由字面值推小數位，上限 `MaxDecimalPlaces = 6`）。

### `NamingHelper.cs`

`ToPascalCase` / `ToDisplayText`（`lastMacAddress` → `Last Mac Address`）/ `ToControlName` / `ToSafeIdentifier` / `IsValidIdentifier` /
`PrefixOf`（`Text`→`txt`、`Int`／`Double`→`nud`、`Bool`→`chk`、`Enum`→`cmb`）。

### `LayoutMetrics.cs`

規格第 5 節的排版常數與尺寸公式，只有 `ScriptBuilder` 使用，算完的結果寫進 Script。

```csharp
public const int Pad = 10;          // 外框線到內容：左、右、下
public const int LabelGap = 10;
public const int CtrlWidth = 160;
public const int LabelHeight = 24;  // 控制項對齊到 Label 的中線
public const int MinRowPitch = 26;  // 相鄰兩列 Label 頂端的最小距離
public const int MinCtrlGap = 2;    // 列距至少要比最高的控制項多出的空隙
public const int TopMargin = 3;     // 第一列的上緣
public const int LabelSlack = 8;    // MeasureText 偏窄，多留一點避免長標籤折行

public static int MeasureLabelWidth(IEnumerable<string> labels, Font font);
public static int MeasureContentTop(Font font);              // GroupBox 標題帶高度
public static int NaturalHeight(ValueKind kind, Font font);  // 控制項自然高度
public static int MeasureRowPitch(int maxCtrlHeight);        // 整個 GroupBox 共用的列距
public static int FirstLabelTop(int contentTop, int maxCtrlHeight);
public static int CtrlLeft(int labelWidth);
public static int CtrlTop(int labelTop, int ctrlHeight);     // 與 Label 共用中線
public static Size MeasureGroupBox(int labelWidth, int lastCtrlBottom);
```

`MeasureContentTop` 與 `NaturalHeight` 都是建一個暫時控制項去量：兩者都隨字型改變，
而 TextBox／ComboBox／NumericUpDown 會忽略外部指定的 `Height`。

### `GenerationScript.cs`

Script 的 POCO，對應規格 4.2 的 JSON。純資料，無 UI 相依。

- `GenerationScript`：`CurrentSchemaVersion = 5`；`SchemaVersion`、`Namespace`、`BaseName`、`SectionName`、`SectionComment`、
  `ControlClassName`、`BinderClassName`、`SettingClassName`、`Layout`、`Fields`
- `ScriptLayout`：`Pad`、`LabelGap`、`CtrlWidth`、`LabelHeight`、`RowMargin`、`TopMargin`、`ContentTop`、`LabelWidth`、
  `GroupBoxName`、`GroupBoxText`、`GroupBoxWidth`、`GroupBoxHeight`
- `ScriptField`：`KeyName`、`Kind`、`PropertyName`、`LabelName`、`LabelText`、`ControlName`、`Description`、`Content`、
  `Min`／`Max`（`double?`）、`DecimalPlaces`、`EnumTypeName`、`Options`、`LabelBounds`、`ControlBounds`、`Visible`、`ReadOnly`
  （建構子預設 `Visible = true`、`ReadOnly = false`，手改 Script 漏寫時以此為準）
- `ScriptEnumOption`：`Value`（ini 原字）、`Member`（enum 成員名）
- `ScriptBounds`：`X`、`Y`、`Width`、`Height`
- `ScriptKind`：五個型別字串常數與 `Is(kind, expected)`（忽略大小寫比對）
- `ScriptDefaults.UnboundedNumeric = 1e15`：`Min`/`Max` 為 `null` 時 NumericUpDown 用的極值（`decimal.MaxValue` 一按上下鍵就溢位）

`Kind` 存字串而不是 enum：手改的人不必查數字，而且 `ValueKind` 屬於 `SectionModel` 那一側，Script 不該相依它。

### `ScriptSerializer.cs`

Newtonsoft 設定集中一處：`Formatting.Indented`、`NullValueHandling.Include`（不適用的欄位也寫出 `null`，手改的人看得出有哪些格子可填）。

- `ToJson` / `FromJson(json, out error)`：解析失敗回 `null` 並給訊息，不讓 `JsonReaderException` 逸出。
- `Save` / `Load(path, out error)`：UTF-8 無 BOM。
- `FileExtension = ".gbscript.json"`、`FileFilter`。

### `ScriptBuilder.cs`

`Build(SectionModel model, string ns, string baseName, Font labelFont)` → `GenerationScript`。
唯一同時使用 `NamingHelper` 與 `LayoutMetrics` 的地方。

- 類別名：`{BaseName}Control` / `{BaseName}Binder` / `{BaseName}`；GroupBox 名 `gbx{Section}`。
- 逐 Field 推導 `PropertyName` / `LabelName` / `LabelText`（`key.Name`，空則拆詞）/ `ControlName` / `EnumTypeName` / `Options[].Member`。
- 無界的 `Min`/`Max`（`±Infinity`）寫 `null`；Double 依 `Content` 的字面值算 `DecimalPlaces`。
- 排版：先量 `LabelWidth`（只量可見列）與 `ContentTop`，再逐列往下堆 `ControlBounds`（自然高度）與 `LabelBounds`（對齊中線），
  最後由末列底端反推 GroupBox 尺寸。`Visible = false` 的列不佔位：座標取下一個可見列的位置，不推進列高。

### `ScriptValidator.cs`

- `Validate(GenerationScript, out IList<string> errors)`：規格 4.4 的清單。識別字用 `NamingHelper.IsValidIdentifier`，
  重名用 `HashSet<string>`（`StringComparer.Ordinal`），訊息帶出是哪個 Field。
- `TryParseBool`：認 `true`/`1`/`yes` 與 `false`/`0`/`no`（忽略大小寫）。`IniCommentFormat` 與屬性表也共用它。

### `GroupBoxRenderer.cs`

`Build(GenerationScript script, ToolTip toolTip)` → `GroupBox`，給 Preview 與 Copy 共用。只讀 Script。

- GroupBox 的 `Name`／`Text`／`Size` 取自 `Layout`，`Location = (0,0)`、`Padding = 0`。
- 依 `Kind` 建 TextBox / NumericUpDown / CheckBox / ComboBox（`DropDownList`），`Bounds` 直接吃 `*Bounds`。
- Label：`AutoSize = false`、`TextAlign = MiddleRight`，掛兩行 tooltip（`Description` 空時只留 `Key Name:`）。
- CheckBox：`Text = ""`、`AutoSize = false`（否則會忽略腳本給的高度）。
- NumericUpDown：`Min`/`Max` 為 `null` 時用 `±ScriptDefaults.UnboundedNumeric`；Double 套 `DecimalPlaces` 與對應的 `Increment`。
- 輸入控制項 `Anchor = Top | Left | Right`，**在 `Location`/`Size` 之後設**。
- `Visible = false` 的列照樣建、照樣加進 GroupBox，只設 `Visible = false`（Copy 以這棵樹當範本）；`ReadOnly` 只讓輸入控制項設 `Enabled = false`。

### `CodeGenerator.cs`

只讀 Script，輸出四個檔的字串。

- `ControlFileName` / `DesignerFileName` / `SettingFileName` / `BinderFileName`。
- `GenerateControl`：UserControl，逐 Field 一個公開屬性、`{PropertyName}ValueChanged` 事件與 private `Set`／`Get`（`InvokeRequired` + `Action` + 局部變數）、寫入前檢查、控制項事件處理常式。
- `GenerateDesigner`：座標直接輸出 `*Bounds`；GroupBox `Dock = Fill`、`Location = (0,0)`、`Padding = 0`；`UserControl.Size` = GroupBox 尺寸。
  輸入控制項區段開頭輸出 `Anchor`（VS 慣例的位置，整段在 `SuspendLayout` 內）。
  `Label.AutoSize = false` 不輸出（那是預設值，設計工具存檔時會洗掉）。
  `Visible = false` 時輸出 `Label.Visible = false` 與控制項 `Visible = false`（區段、事件掛載之前）；`ReadOnly = true` 時輸出控制項 `Enabled = false`（`Location` 之前）。
- `GenerateSetting`：enum（成員取 `Options[].Member`）+ POCO。
- `GenerateBinder`：訂閱事件、`Setting` 複本／失敗還原、逐欄屬性。
  Double 的 NumericUpDown 要顯式轉換：`nudX.Value = (decimal)value`、`(double)nudX.Value`。
- `GenerateControl` / `GenerateSetting` / `GenerateBinder` 不看 `Visible`／`ReadOnly`：隱藏或唯讀的欄位資料結構照常產生。

### `ClipboardExporter.cs`

`CopyToClipboard(script, out error)`：`GroupBoxRenderer.Build` 建離線控制項樹當範本 → 在離線 `DesignSurface` 上用
`IDesignerHost.CreateComponent` 建元件 → 依白名單用 `TypeDescriptor` 抄屬性 → `CodeDomComponentSerializationService(surface)` 序列化 →
以 `CF_DESIGNERCOMPONENTS_V2` 放上剪貼簿。另有 `Serialize`、`Describe`（把位元組還原成文字描述，給驗證用）、`NamesOf`。

使用這組 API 的注意事項：

1. `new CodeDomComponentSerializationService()`（無參數）會在 `SerializationStore.Close()` 擲 `NullReferenceException`。
2. 沒有設計工具主機時，屬性不會被序列化，只剩「建一個元件」的空殼——屬性是靠主機的變更通知累積的，所以一定要開 `DesignSurface`，
   元件也一定要由主機建立（控制項名稱取自 `ISite.Name`）。
3. `DesignSurface` 不會自己登記 `ComponentSerializationService`，`GetService` 回傳 `null`，要自己 new。
4. `ComboBox.Items` 是唯讀集合，直接加完要自己發 `IComponentChangeService` 通知，否則不會被序列化。
5. 還原檢查（`Describe`）必須在 `using (surface)` 裡做完再回傳字串：元件屬於那個主機，主機 Dispose 後就全空了。

白名單順序：`AutoSize → Text → TextAlign → Padding → DropDownStyle → FormattingEnabled → Checked → CheckState → DecimalPlaces →
Increment → Minimum → Maximum → Value → Location → Size → Anchor → Enabled → Visible`。

### `FolderSelectDialog.cs`

Vista 風格的選資料夾對話框：`IFileOpenDialog` + `FOS_PICKFOLDERS | FOS_FORCEFILESYSTEM`，可直接貼路徑。
同檔的 `FolderNameEditor` 是給屬性窗用的 `UITypeEditor`。

### `MainForm.cs` / `MainForm.Designer.cs`

`#region Framework`（SubPanelMode／版面方向／浮動視窗）是共用版面框架，不動它；功能程式碼都在 `#region Analysis / Rendering / Generator`。
控制項結構與命名見規格第 8 節。

**狀態欄位**

| 欄位 | 用途 |
|---|---|
| `_model` | Analysis 的結果，餵 Config 分頁，也是 Update 反寫的來源 |
| `_script` | 當下 Script，Export／Copy／Preview 的唯一輸入 |
| `_analyzedText` | 上一次 Analysis／Update 時的 `txtTextContent`，決定 btnAnalysis |
| `_baselineIni` / `_baselineNamespace` / `_baselineBaseName` | `HasPendingChanges()` 的比較基準 |
| `_awaitingFirstUpdate` | Analysis 成功後、Update 之前為 `true`，期間 btnUpdate 一律可用 |
| `_suspendEditorEvents` | 程式填屬性表時暫停編輯事件 |
| `_rowControls` | `PropertyRow` → 該列的 Label 與編輯控制項，用於整列顯示／隱藏 |
| `_fieldErrors` | 目前選取的 Key 中不合法的欄位與錯誤訊息 |

**Analysis／Update／按鈕狀態**

- `BtnAnalysis_Click`：有 `HasPendingChanges()` 先跳確認 → 放掉 `_model`、清畫面 → `IniAnalyzer.Parse` → 填 Config 分頁
  （`txtNamespace` 預設 `CustomSetting`、`txtBaseName` 預設 `ToSafeIdentifier(Section)`）→ `ResetChangeBaseline` → `_awaitingFirstUpdate = true` → `RunRendering(false)`。
  解析失敗：`txtTextContent` 轉 `LightPink`、`SetScript(null)`、清 Preview。
- `RunRendering(bool switchTab)` → `bool`：`LogFieldErrors` → `BaseName` 合法 → `ScriptBuilder.Build` → `ScriptValidator.Validate` → `SetScript` → `RenderPreview`。
- `BtnUpdate_Click`：`LogFieldErrors` → `RunRendering(false)` 成功才 `txtTextContent = IniWriter.Write(_model)` → `ResetChangeBaseline` → `_awaitingFirstUpdate = false`。
- `UpdateCommandState`：`tabAnalysisResult` ← `_model != null || _script != null`；`btnAnalysis` ← 文字與 `_analyzedText` 不同；
  `btnUpdate` ← `_model != null && (_awaitingFirstUpdate || HasPendingChanges())`。
- `HasPendingChanges`：`IniWriter.Write(_model)`、Namespace、BaseName 任一與基準不同。
- `ChangeTracking_TextChanged`（`txtTextContent`／`txtNamespace`／`txtBaseName`）→ `UpdateCommandState`。
- `TxtSectionComment_TextChanged`：寫回 `_model.Comment` → `UpdateCommandState`。

**屬性表**（`pnlValueProperty` ▸ `tlpValueProperty`，規格第 3 節）

| 成員 | 用途 |
|---|---|
| `PropertyRow` | 十列的順序：KeyName／Name／Type／Options／Min／Max／Content／Description／Visible／ReadOnly |
| `InitializePropertyEditors` | 建構子呼叫：填 `cmbPropType`、建 `_rowControls`、清空 |
| `ClearPropertyEditors` | 清空所有欄位與標記，停用面板 |
| `LstKeyList_SelectedIndexChanged` | 填表（暫停事件）→ `ApplyContentEditor` → `ApplyRowVisibility` → 清標記 → `RevalidateRows`，啟用面板 |
| `ApplyContentEditor` / `ShowContentEditor` | 依型別在 `pnlPropContent` 內只顯示一個：Enum 且有 Options → `cmbPropContent`；Bool → `chkPropContent`；其餘 → `txtPropContent` |
| `RowApplies` / `ApplyRowVisibility` / `SetRowVisible` | 依 `KindRules` 隱藏 Options／Min／Max；隱藏時清標記 |
| `PropertyText_TextChanged` | 所有 TextBox 共用：寫回 model → `RevalidateRows` → `UpdateCommandState`；Options 改走 `RefreshRows(key, false)` |
| `CmbPropType_SelectedIndexChanged` | 換型別、Min/Max 重設為無界慣例值、`RefreshRows(key, true)` |
| `CmbPropContent_SelectedIndexChanged` / `PropertyCheck_CheckedChanged` | 寫回 Content／Visible／ReadOnly |
| `RefreshRows` | 暫停事件下：同步 Min/Max 文字（換型別時）→ 換 Content 控制項（換成 Bool 時同步 Content）→ 列可見性 → 重驗 |
| `ValidateField` / `ValidateContent` / `CheckRange` | 單欄驗證，回傳錯誤訊息或 `null` |
| `RevalidateRows` | 重驗 Options／Min／Max／Content，不適用的列一律清標記 |
| `MarkField` / `ClearFieldMarks` | 更新 `_fieldErrors`、底色（`LightPink`／`Color.Empty`）與 `tipKeyInfo` tooltip；Content 三種控制項一起標 |
| `PropertyEditor_Leave` | 離開 Options／Min／Max／Content 時仍不合法才 Log |
| `LogFieldErrors` | 有紅底欄位時逐一 Log 並回傳 `true`，Rendering／Update 據此擋下 |
| `ValueText` | Options／Min／Max 讀文字框原文（才驗得出解析失敗）；Content 讀 `key.Content` |

兩個 ComboBox 都是 `DropDownList` + `FlatStyle.Flat`：`DropDownList` 在系統樣式下會忽略 `BackColor`，`Flat` 才顯示得出紅底。

**Script／Export／Copy**

- `SetScript`：同步 `txtScript`、`tsmiSaveScript.Enabled`、`UpdateCommandState`。`RenderPreview`：清空 `pnlPreview` 後依 Script 重畫。
- `BtnExport_Click`：Script 驗證 → `ConfirmExport`（列出四檔與內容）→ `FolderSelectDialog` → `ConfirmOverwrite` → 寫四檔（UTF-8 含 BOM）。
- `BtnCopy_Click`：`ClipboardExporter.CopyToClipboard`，成功後 `tipCopied` 氣泡提示。
- `TsmiLoadScript_Click` / `TsmiSaveScript_Click`：`ScriptSerializer.Load` → `ScriptValidator.Validate` → `SetScript` + `RenderPreview`；存檔預設 `{BaseName}.gbscript.json`。

---

## 建置

```powershell
$msb = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
& $msb GroupBoxGenerator.sln /t:Build /p:Configuration=Debug /v:minimal /nologo
```

須零錯誤零警告。輸出為單一的 `bin\Debug\GroupBoxGenerator.exe`。

---

## 驗證

### 相依方向靜態檢查

```powershell
Select-String -Path CodeGenerator.cs,GroupBoxRenderer.cs,ClipboardExporter.cs -Pattern 'NamingHelper|LayoutMetrics|SectionModel|KeyModel|ValueKind|KindRules' |
    Where-Object { $_.Line.Trim() -notmatch '^///?' }
```

須**零命中**。過濾註解行是必要的：這三個檔的類別註解本身就寫著「不得呼叫 NamingHelper／LayoutMetrics」。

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

| # | 動作 | 預期 |
|---|---|---|
| 1 | 剛啟動 | tabAnalysisResult、Analysis、Update 全部停用 |
| 2 | 貼入 ini | Analysis 可用 |
| 3 | 按 Analysis | `txtSectionName` = `General`；Log 出現 `WARN ignored section: Network`；`lstKeyList` 5 筆；接著出現 `Rendering start` / `Rendering done`，停在 Config 分頁；tabAnalysisResult 可用、Analysis 停用、**Update 可用** |
| 4 | 不改任何欄位，直接按 Update | `txtTextContent` 換成結構化註解格式；Analysis、Update 都停用 |
| 5 | 點 `type` | Type = Enum、Options = `mock,real,sim`、Content 是下拉且選 `mock`、Description = `連線型態 預設 mock`；Min/Max 兩列不在畫面上 |
| 6 | 點 `hostCallLogLevel` | Type = Int（`0` 不算 Bool）、Min/Max 可編輯、Options 不在畫面上、Content 是 TextBox |
| 7 | 點 `enableTrace` | Type = Bool、Content 是 CheckBox 且未勾 |
| 8 | 從 `lstKeyList` 按 Tab 一路往下 | 依序進入 Name → Type → Options/Min/Max（只有可見的）→ Content → Description → Visible → ReadOnly，跳過 KeyName；超出可視區時面板自動捲動 |
| 9 | `hostCallLogLevel` 的 Content 打 `abc` | 立即轉 `LightPink`，hover 顯示錯誤訊息；離開欄位時 Log 一筆；Update 可用，按下被擋並逐一 Log 錯誤，`txtTextContent` 不變 |
| 10 | 承 9 改回 `0` | 紅底消失；Update 回到停用 |
| 11 | Min 打 `10`、Max 打 `5` | Min／Max 都轉紅（Min > Max）；Content `0` 也轉紅（不在範圍內） |
| 12 | `hostCallLogLevel` 的 Type 改選 Enum | 立即：Min/Max 消失、Options 出現且紅、Content 是 TextBox 且紅 |
| 13 | 承 12，Options 打 `0,1,2` | Options 紅底消失；Content 換成下拉並選回 `0` |
| 14 | 承 13，Type 改選 Bool | Options 消失、Content 換成 CheckBox |
| 15 | 承 14，Type 改選 Double | Min/Max 出現且為 `-Inf` / `Inf`；Content 是 TextBox，內容 `False` 不是數值所以轉紅 |
| 16 | Description 輸入兩行文字 → Update | `txtTextContent` 該 Key 出現 `; Description:` 與兩行 `;   ...`；再 Analysis 讀回仍是兩行 |
| 17 | 改 Section 註解 | Update 可用；改回原文又停用；Update 後註解寫在 `[General]` 之前，Config ▸ Script 的 `SectionComment` 跟著變 |
| 18 | 改 BaseName → Update | Script 的類別名換成新 BaseName、`txtTextContent` 換成反寫結果、Analysis 與 Update 都停用 |
| 19 | 勾掉某個 Key 的 Visible → Update | Preview 少一列、不留空位；勾回去 Update 又出現 |
| 20 | 勾選某個 Key 的 ReadOnly → Update | Preview 該列輸入控制項變灰 |
| 21 | 屬性表有未 Update 的修改，改一下 `txtTextContent` 再按 Analysis | 跳「要放棄這些修改嗎」；按「否」→ Log `Analysis cancelled (pending changes kept)`，屬性表不變 |
| 22 | 承 21 按「是」 | 重新 Analysis，屬性表回到 ini 的內容 |
| 23 | 只按過 Analysis、沒改任何欄位，改 `txtTextContent` 再按 Analysis | 不跳確認，直接重新 Analysis |
| 24 | 切到 Preview | 看到 GroupBox；`type` 可下拉、`enableTrace` 是無文字 CheckBox、`hostCallLogLevel` 是 NumericUpDown |
| 25 | 切到 Config ▸ Script 子分頁 | 完整 JSON、5 個 Field、每個都有 `*Bounds`；`type` 的 `Options` 是 `Value`/`Member` 成對；非 Enum 的 `Options` 是 `null` |
| 26 | hover Preview 上的 `Type` 標籤／`Recent Version` 標籤 | 前者兩行 tooltip（Key Name + Description），後者只有一行 |
| 27 | 按 Copy | 氣泡提示「已複製」；Log 一筆 |
| 28 | 按 Export | 先跳確認視窗，列出四個檔名、`enum GENERAL_TYPE`、Namespace、欄位數；按「確定」→ 選目錄 → 產出四檔 |
| 29 | 再按一次 Export 選同目錄 | 確認視窗之後跳覆寫確認 |
| 30 | Export 確認視窗按「取消」 | 不開選目錄對話框，Log `Export cancelled` |
| 31 | ini 改成沒有任何 Section 的文字再按 Analysis | `txtTextContent` 轉 `LightPink`、Log `Analysis aborted`；Script、Preview 清空，Save Script 置灰，tabAnalysisResult 停用 |

### Script 專項

| # | 動作 | 預期 |
|---|---|---|
| S1 | File ▸ Save Script | 產出 `General.gbscript.json`，用編輯器打開可讀 |
| S2 | 關掉程式重開，直接 File ▸ Load Script 選 S1 的檔 | 載入成功、`txtScript` 有內容、Preview 畫得出來、tabAnalysisResult 可用；完全沒按過 Analysis |
| S3 | 承 S2 直接按 Export | 正常產出四檔，內容與 S1 那份相同 |
| S4 | 外部把 `LabelText` 從 `Type` 改成 `Connection Mode`，Load | Preview 的標籤變了；產出的 Designer 也是新文字 |
| S5 | 外部把 `ControlName` 從 `cmbType` 改成 `cmbConnMode`，Load 後 Export | 產出的 Designer 與控制項程式碼都用新名字，可編譯 |
| S6 | 外部把 `Layout.CtrlWidth` 與所有 `ControlBounds.Width` 改成 240，Load | Preview 變寬；產出的 Designer 也變寬 |
| S7 | 外部把 `Options[0].Member` 從 `Mock` 改成 `MockMode`，Load 後 Export | enum 成員是 `MockMode`，Preview 下拉仍顯示 `mock` |
| S8 | 外部把兩個 Field 的 `ControlName` 改成相同，Load | 擋下、Log ERROR 指出重名、保留原本的 Script |
| S9 | 外部把 `PropertyName` 改成 `1abc`，Load | 擋下、Log ERROR 指出非法識別字 |
| S10 | 外部把 `SchemaVersion` 改成 5 以外的數字，Load | 擋下、Log ERROR |
| S11 | 外部把 JSON 弄壞（少一個 `}`），Load | 擋下、Log ERROR 帶解析訊息、不當掉 |
| S12 | Load 一份與 Config 分頁不同的 Script 後按 Export | 照 Script 產碼，不出現任何不一致警告 |
| S13 | 啟動後尚無 Script 時打開 File 選單 | `Save Script` 置灰 |
| S14 | 外部刪掉某個 Field 的 `"ReadOnly": false`，Load | 視為 `false` |

### 產出物回檢

把產出的四個檔加進空白 WinForms 測試專案，確認：

- 可編譯，零警告
- Visual Studio 設計工具能開啟 `GeneralControl` 並正常顯示版面，且與 Preview 一致
- `new GeneralBinder(ctrl).Setting` 取得的值正確；指定回 `Setting` 後再讀不遺失值（含隱藏與唯讀的欄位）
- 從背景執行緒設定 `ctrl.Type` 不會擲 `InvalidOperationException`
- Visible = False 的欄位在 Designer 中 Label 與控制項皆為 `Visible = false`；ReadOnly = True 的欄位控制項為 `Enabled = false`

### Copy 貼上

在 Visual Studio 的 WinForms 設計工具中貼上 Copy 的內容，確認 GroupBox、Label、輸入控制項的名稱、座標、尺寸、文字、候選項目、
NumericUpDown 的小數位與範圍都正確；隱藏列在屬性窗為 `Visible = False`、唯讀列為 `Enabled = False`。
貼上後 ComboBox 為未選取狀態（`SelectedIndex` 不會被序列化），屬已知限制。

這一項取決於 Visual Studio 端的反序列化實作，只能人工確認。序列化 → 反序列化的來回一致可用 `ClipboardExporter.Describe` 自動驗。
