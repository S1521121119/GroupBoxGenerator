# GroupBoxGenerator 規格書

> 本檔描述功能規格。實作方式與驗證方式見 [implementation-plan.md](implementation-plan.md)。
> 新開對話時，請先讀這兩份檔案再動工。

---

## 0. 目標環境

.NET Framework 4.8 / WinForms / C# 7.3。

ini 解析用 `ini-parser 2.5.2`（已還原於 `packages\ini-parser.2.5.2\lib\net20\INIFileParser.dll`，csproj 已參考）。

Script 序列化用 `Newtonsoft.Json 13.0.3`（net45 lib，適用 net48）。

Copy 到設計工具需參考 `System.Design`（`DesignSurface` 與 `CodeDomComponentSerializationService` 都在裡面）。

發佈形式為**單一 exe**：`Costura.Fody 6.2.0`（搭配 `Fody 6.9.3`，`FodyWeavers.xml` 只開 `<Costura />`）在建置時把
`INIFileParser.dll`、`Newtonsoft.Json.dll` 內嵌進 `GroupBoxGenerator.exe`。csproj 另設
`AllowedReferenceRelatedFileExtensions = .pdb`，參考組件的 XML 文件檔不複製到輸出目錄。

已驗證可用 API：

- `IniParser.Parser.IniDataParser`：`Parse(string)` → `IniData`（不需寫暫存檔）、`Configuration`、`HasError`、`Errors`
- `IniParser.Model.SectionData`：`SectionName`、`Comments`、`TrailingComments`、`Keys`
- `IniParser.Model.KeyData`：`KeyName`、`Value`、`Comments`
- `IniParser.Model.Configuration.IniParserConfiguration`：`CommentString`、`CommentRegex`、`ThrowExceptionsOnError`、`SkipInvalidLines`、`CaseInsensitive`

## 管線總覽

```
ini text (txtTextContent) ──Analysis──▶ Config 分頁 ────────Rendering（自動）──▶ Script (JSON) ──┬──Export──▶ 三個 .cs
          ▲                                     │                                               ├──Copy────▶ 剪貼簿（貼進 VS 設計工具）
          └──────────── Update（反寫）─────────┘                         File ▸ Load ──┘└──────────▶ Preview 分頁
```

- **Analysis**：ini 文字 → Config 分頁（Section／Key 清單／屬性表），接著**自動跑一次 Rendering**。
- **Update**：Config 分頁當下內容 → 重跑 Rendering → 成功後反寫成 ini 文字（帶結構化註解）放回 `txtTextContent`。Analysis 的反向。
- **Rendering**：Config 分頁當下內容 → **Script**，再由 Script 畫出 Preview。**沒有獨立按鈕**，由 Analysis 與 Update 觸發。
- **Export**：**只讀 Script** → 四個 .cs 檔。
- **Copy**：**只讀 Script** → 剪貼簿，可直接貼進 Visual Studio 的 WinForms 設計工具畫面。

Analysis 與 Update 兩顆按鈕**依內容有沒有改變決定是否可用**，規則見第 11 節。

Script 是**自足**的：所有識別字、座標、尺寸、enum 成員名在產生 Script 時就已推導完畢並寫死在裡面。因此手上只要有一份 Script 檔就能產碼，不需要原始 ini、不需要 Config 分頁狀態。使用者可以存檔、用任意文字編輯器手改、再載回來產碼。

## 輸入

`txtTextContent` 放入 ini 的 Section（只支援一個 Section）。例如：

```ini
[General]
lastMacAddress=C0:18:50:91:34:73
recentVersion=1.0.0.911
type=mock
hostCallLogLevel=0
```

---

## 1. Analysis（btnAnalysis）

1. 先放掉上一份 model（`_model = null`），再清空 `txtSectionName` / `txtSectionComment` / `lstKeyList` / 屬性表（`ClearPropertyEditors`）。
   順序有意義：`txtSectionComment` 一改就會寫回 model，先放掉才不會把空字串寫進上一份 model。
2. `IniDataParser.Parse(txtTextContent.Text)` 解析（`ThrowExceptionsOnError = false`、`SkipInvalidLines = true`，解析錯誤逐條寫 Log）。
3. **只取第一個 Section**；其餘逐條 `WARN ignored section: {name}`，不擋流程。
4. `txtSectionName` ← SectionName；`txtSectionComment` ← Section 註解（`Comments`，去掉 `;` 前綴）。
5. `lstKeyList` ← Key 清單。選取項目 → 刷新屬性表（第 3 節）。
6. 完成後**自動跑一次 Rendering**（`RunRendering(false)`），但**留在 Config 分頁**不切走。
7. **btnUpdate 隨即可用**，直到第一次 Update 成功為止（第 11 節）——剛分析完的 ini 不必改任何東西，就能直接 Update 成標準的註解結構。

> Analysis 的重點是讓人檢視 Config，所以不跳去 Preview；要看畫面就自己切到 Preview 分頁。

**Section 註解可編輯**：`txtSectionComment`（多行）一改就寫回 `SectionModel.Comment`。Update 時由 `IniWriter` 逐行寫在 `[Name]` 之前，
也會帶進 Script 的 `SectionComment`；因為它會改變反寫的 ini 文字，`HasPendingChanges` 自然看得到，btnUpdate 隨之亮起。
`txtSectionName` 維持唯讀。

解析不出任何 Section 時（`IniAnalyzer.Parse` 回傳 `null`），`txtTextContent` 底色轉 `LightPink` 並 Log `Analysis aborted`；
下一次按 Analysis 會先把底色還原成 `Window`。

失敗時**一併清掉 Script**（`txtScript` 清空、Preview 清空、Save Script 置灰）。既有的 Script 屬於上一份 ini，
留著會讓 Preview／Copy／Export 對著已經不存在的內容動作。結果 `_model` 與 `_script` 都是 `null`，`tabAnalysisResult` 隨之停用。

**Config 分頁有尚未 Update 的修改時**（第 11 節的 `HasPendingChanges`），按 Analysis 會先跳 `MessageBox`（YesNo、警告圖示）：
「Config 分頁有尚未 Update 的修改，重新 Analysis 會放棄這些修改。要繼續嗎？」選「否」→ Log `Analysis cancelled (pending changes kept)`，什麼都不動。

### 註解的兩條解析路徑

Key 註解先試**結構化格式**（見下一節）；認不出來才走無結構的路徑——整段註解當說明、`{a|b|c}` regex 抓候選、其餘靠值推斷。

兩條路的差別只在資訊量：結構化註解連 `Type`、`Min`、`Max`、顯示名、候選值逐項說明都寫死在裡面，
所以 `ini → Analysis → Update → ini` 是**穩定**的——手動改過的型別不會在下一次 Analysis 被值推斷蓋掉。

### ini 註解結構

Update 反寫產出、Analysis 讀回的格式。區塊順序固定：

```ini
; Name: PA Minimum Voltage
; Description:
;   PA 最小電壓
;   量測下限
; Type: Double
; Option: {FCT|RUNIN|AFT}
;   FCT: 功能測試
;   RUNIN: 老化
;   AFT: 最終測試
; Min: 0
; Max: 5
Voltage_PA_min=3.14
```

| 區塊 | 語意 | 輸出條件 |
|---|---|---|
| `Name` | Label 顯示名，覆寫自動拆詞的結果 | 一律輸出 |
| `Description` | 說明文字，可多行（續行縮排） | 非空才輸出 |
| `Type` | `Text` / `Int` / `Double` / `Bool` / `Enum` | 一律輸出 |
| `Option` | `{a\|b\|c}` 候選清單，子項 `x: 說明` 逐一對應 | 只在 `Type=Enum` |
| `Min` / `Max` | 數值邊界 | 只在 `Type` 為 `Int`／`Double`，**且不等於該型別的無界慣例值** |
| `Visible` | 畫不畫這一列，`True`／`False` | 只在 `False`（輸出 `; Visible: False`） |
| `ReadOnly` | 是否唯讀（看得到、改不了），`True`／`False` | 只在 `True`（輸出 `; ReadOnly: True`） |

無界慣例值：`Int` 是 `int.MinValue` / `int.MaxValue`，`Double` 是 `-Inf` / `Inf`。

**解析規則**

- 判定為結構化的條件：去掉 `;` 後的**第一行非空行**是 `Name:`。不符就整段走無結構的路徑。
- 標頭 = 八個關鍵字之一接冒號（忽略大小寫）；其餘行都算上一個標頭的續行。
- `Visible:`／`ReadOnly:` 取第一行以 bool 解析（true/false/yes/no/1/0），讀不出來＝沒寫，維持預設（`Visible` 為 `True`、`ReadOnly` 為 `False`）。
- `Type:` 認不得的字樣 → 該 Key 退回值推斷，不擋流程。
- 只有實際寫出來的區塊會被採用；沒寫的 `Min`/`Max` 各自套該型別的無界慣例值。

> **候選值的逐項說明只存在 `KeyModel`**，不進 Script、不影響產碼。它的用途單純是讓 Update 能原樣寫回去，
> 不會因為在程式裡繞一圈就把人寫的說明弄丟。

---

## 2. 型別推斷

結構化註解寫了 `Type:` 就直接採用；沒寫才推斷。推斷順序 **Enum → Bool → Int → Double → Text**：

| Type | 推斷條件 | 渲染控制項 | 前綴 | CLR 型別 |
|---|---|---|---|---|
| Enum | Key 註解含 `{a\|b\|c}` 結構 | ComboBox（`DropDownList`） | `cmb` | 產出的 enum |
| Bool | 值為 true/false/yes/no（忽略大小寫） | CheckBox | `chk` | `bool` |
| Int | `int.TryParse` 成功 | NumericUpDown | `nud` | `int` |
| Double | `double.TryParse` 成功（排除 NaN／Infinity） | NumericUpDown（帶小數位） | `nud` | `double` |
| Text | fallback | TextBox | `txt` | `string` |

> **Double 排在 Int 之後**：`3` 兩者都認得，先到先贏才不會把整數欄位變成帶小數的框。
> 反過來要把 `3` 當成 Double，在屬性表手動改 Type 即可。

### Double 的細節

- **小數位數**由值的字面值推：`3.14` → 2 位，沒有小數點 → 1 位（給 0 位等於退化成整數框），上限 6 位。
  算出來寫進 Script 的 `DecimalPlaces`，同時決定 NumericUpDown 的 `Increment`（2 位 → `0.01`）。
- 控制項與 Int 同樣是 `NumericUpDown`，但它的 `Value` 是 `decimal`，所以產出的碼要顯式轉換：
  `nudX.Value = (decimal)value` 與 `(double)nudX.Value`。
- **無界不能寫 `±Infinity`**：`decimal` 沒有無限大，JSON 也沒有 Infinity 字面值。
  Script 裡寫 `null`，Preview 與 Designer 各自退回一個安全的極值（`1e15`，而不是 `decimal.MaxValue`
  ——後者一按上下鍵就會溢位）。

> **`0` / `1` 不算 Bool**：推斷順序是 Bool 先於 Int，若把 `0`/`1` 列進 Bool 候選，
> 像 `hostCallLogLevel=0` 這種等級值就永遠推不出 Int，第 3 節的 Min/Max 兩列也就沒有用武之地。
> 代價是 `enableTrace=0` 會被推成 Int，需要在屬性表手動改 Type——這條路是通的，反過來則不通。

### Enum 候選值來源（兩條路都保留）

- regex 掃 Key 註解抓 `{...|...|...}`，忽略大括號內外的空白與其他文字。
  `; 連線型態 { mock | real |sim } 預設 mock` → 候選 `mock`/`real`/`sim`，Comment 顯示 `連線型態 預設 mock`。
- 抓到的候選填進屬性表的 `Options` 欄作為預設，使用者可手動增刪改。

**Rendering 以屬性表當下內容為準**，不回頭讀 ini。改 ini 後重按 Analysis 等同重載預設值。

---

## 3. 屬性表（`pnlValueProperty`：`[Label] [編輯控制項]` 逐列排列）

一列一個屬性，左邊 Label、右邊依值的型別選編輯控制項。列順序與 ini 註解結構的區塊順序一致：

| 屬性 | 編輯控制項 | 說明 |
|---|---|---|
| KeyName | `txtPropKeyName`：TextBox（唯讀，Tab 跳過） | ini 原始 key |
| Name | `txtPropName`：TextBox | Label 顯示名，對應 `; Name:`。預設為 KeyName 拆詞的結果 |
| Type | `cmbPropType`：ComboBox（`DropDownList`） | Text / Int / Double / Bool / Enum |
| Options | `txtPropOptions`：TextBox（逗號分隔） | 非 Enum 時**隱藏** |
| Min | `txtPropMin`：TextBox | 非數值型別時**隱藏**。可填 `-Inf` |
| Max | `txtPropMax`：TextBox | 非數值型別時**隱藏**。可填 `Inf` |
| Content | 依 Type 切換 | Enum **且 Options 非空**→`cmbPropContent`（ComboBox）／Bool→`chkPropContent`（CheckBox）／其餘（Text、Int、Double）→`txtPropContent`（TextBox） |
| Description | `txtPropDescription`：多行 TextBox | 對應 `; Description:`，可多行。高度為單行的 3 倍（66px），帶垂直捲軸；Enter 換行，Tab 照樣跳下一欄 |
| Visible | `chkPropVisible`：CheckBox | 對應 `; Visible:`，預設 True。False → 該列不畫、不佔位 |
| ReadOnly | `chkPropReadOnly`：CheckBox | 對應 `; ReadOnly:`，預設 False。勾選 → 唯讀，輸入控制項停用 |

選控制項的原則：**數值（Int／Double）與文字用 TextBox，列舉用 ComboBox，布林用 CheckBox**。

**Visible／ReadOnly 只管畫面**：不論設成什麼，Export 的 POCO、控制項屬性與事件、Binder 都照樣產生，
隱藏或唯讀的欄位值仍然進得去、讀得出來。兩列一律顯示、不驗證，一勾就寫回 model。

**用不到的列直接隱藏，不置灰**——置灰只是說「不能改」，隱藏才說得清「這個型別根本沒有這個概念」。

適用性判斷集中在 `KindRules` 一處（`MainForm.RowApplies` 轉問它），與第 9 節 Update 反寫的區塊取捨、以及範圍驗證共用同一套規則：

| 欄位 | Text | Int | Double | Bool | Enum |
|---|---|---|---|---|---|
| Options | – | – | – | – | ✓ |
| Min / Max | – | ✓ | ✓ | – | – |

切換 Type 時 `Min`/`Max` 會**重設為新型別的無界慣例值**（Int → int 極值、Double → `±Inf`）；
前一個型別留下來的邊界對新型別沒有意義，留著只會誤導。

### 版面

- `pnlValueProperty`（`AutoScroll`）放在 `tlpKeyProperty` 右欄，裡面是 `tlpValueProperty`（`Dock = Top`、`AutoSize`）：
  兩欄，Label 欄 `AutoSize`、編輯欄 `Percent 100`；十列的 `RowStyle` 全是 `AutoSize`。
  內容比可視區高時出現垂直捲軸；Tab 到看不見的欄位會自動捲過去。
- Label `Anchor = Left`（與同列控制項垂直置中）；Description 的 Label 改 `Top | Left` 靠上，對齊多行框的第一行。
- 編輯控制項 `Anchor = Left | Right`，隨面板寬度伸縮；CheckBox 只 `Anchor = Left`。
- **隱藏一列**＝把該列的 Label 與編輯控制項一起設 `Visible = false`（對照表 `_rowControls`）。列是 `AutoSize`，高度自動歸零，Tab 也會跳過。
- **Content 的三種控制項**放在同一格的 `pnlPropContent` 裡（皆 `Dock = Fill`），一次只顯示一個（`ShowContentEditor`）。
- Tab 順序：`lstKeyList` → 屬性表各欄由上而下。
- 沒有選取 Key 時清空所有欄位，整個面板停用（`pnlValueProperty.Enabled = false`）。

> 每個欄位都是獨立的控制項，Tab 直接跳到下一個欄位，輸入完一欄就能接著輸入下一欄。

### 寫回時機

每個控制項**一改就寫回 `KeyModel`**，不等離開欄位，btnUpdate 也立刻反映「內容變了」：

| 控制項 | 事件 | 寫回 |
|---|---|---|
| TextBox（Name／Options／Min／Max／Content／Description） | `TextChanged` | 對應欄位；Min/Max 解析不了時寫回該型別的無界慣例值（紅底照樣擋住 Rendering） |
| `cmbPropType` | `SelectedIndexChanged` | 換型別並重建，見下一小節 |
| `cmbPropContent` | `SelectedIndexChanged` | `Content` |
| CheckBox（Content／Visible／ReadOnly） | `CheckedChanged` | Bool 的 `Content` 寫 `True`／`False`；`Visible`／`ReadOnly` |

程式自己填表時（切換 Key、重建）以 `_suspendEditorEvents` 暫停這些事件，避免把填表當成使用者修改。

Options 一改就重建 Content（`RefreshRows(key, false)`）：Content 下拉的候選來源就是 Options，不重建下拉會停在修改前的清單。

### Type 切換立即生效

Type 下拉**一選就生效**（`SelectedIndexChanged`），依序做：

1. 寫回 `KeyModel.Kind`，`Min`/`Max` 重設為新型別的無界慣例值（同步更新那兩欄的文字）。
2. 切換 Content 的編輯控制項（TextBox／ComboBox／CheckBox，規則見上表）。改成 Bool 時，Content 同步成勾選框顯示的 `True`/`False`——
   畫面與 model 不能各說各話。
3. 依新型別顯示／隱藏 Options、Min、Max 三列。
4. 重驗整組適用的欄位。

範例（Type = Enum 時，Min/Max 兩列不存在於畫面上）：

```
KeyName     [type            ]   ← 唯讀
Name        [Type            ]
Type        [Enum          v ]
Options     [mock,real,sim   ]
Content     [mock          v ]
Description [連線型態 預設 mock]
            [                ]
            [                ]
Visible     [x]
ReadOnly    [ ]
```

### 驗證

**每次修改即時驗**：解析不了或不合法的欄位底色轉 **`LightPink`**，滑鼠停在欄位上會以 tooltip（`tipKeyInfo`）顯示錯誤訊息。
錯誤記在 `_fieldErrors`。**離開該欄位（`Leave`）時若仍不合法，Log 一筆**——放在離開而不是 `TextChanged`，
逐字輸入的中間狀態（例如只打了一個負號）才不會洗版。

**切換 Key 時也立即驗一次**，從 ini 讀進來就不合法的值一選到就看得到紅底，不必等編輯過。

Rendering／Update 時若仍有紅底欄位，**逐一 Log 錯誤後擋下**（`LogFieldErrors`）。

**但不擋輸入、也不擋游標離開**——只標紅，人可以自由移動。

> 擋下離開編輯看似嚴謹，實際上會把人鎖死在欄位裡：
> 這些欄位彼此牽連，有些欄位的問題根本不在它自己身上。
> 把 Type 從 Text 改成 Enum 的當下，Content 必然驗不過（還沒有任何候選值），
> 而要修好它得先去填 Options——如果游標離不開 Content，就再也動不了。
> 真正的關卡放在 Rendering／Update 的「還有紅底就擋下」，以及產碼前的 Script 驗證。

同理，**Type 改成 Enum 而 Options 還空著時，Content 給的是文字框而不是空下拉**。
空下拉選不到東西、原本的值也看不到，等於是條死路；文字框至少留著原值，
等 Options 填好再自動換成下拉，原值若在候選清單裡就直接接回去。

欄位之間會互相影響，所以**任何一欄改動後都重驗整組（Options／Min／Max／Content）**，
不能只驗剛編輯的那一欄，否則紅底會停在過期的狀態（例如 Options 填好了，Content 卻還紅著）。
Content 的三種控制項一起標記，換型別後紅底才不會留在看不見的那一個上。

驗證項目：

- Type=Enum 但 Options 空
- Min > Max
- Min/Max 非合法數值（`-Inf` / `Inf` 算合法）
- Type=Enum 時 Content 不在 Options 清單中
- Content 無法轉成 Type 對應型別（Int／Double 解析失敗），或落在 Min/Max 之外

不適用目前型別的欄位（隱藏的列）**不列入**檢查，隱藏時順手清掉標記——看不見的紅底擋住 Rendering 只會讓人一頭霧水。

> Export 不看屬性表，因此這組驗證只在 Rendering 這一關把守；Script 自己另有一組驗證，見第 4.4 節。

---

## 4. Script（中間層）

### 4.1 定位

Script 是 Config 分頁與 Export／Copy 之間的**唯一介面**。

- Rendering 是唯一的 Script **產生者**（另一條路是從檔案載入）。
- Export、Copy、Preview 只從 Script 取資料，是 Script 的**消費者**。
- **Script 是唯一真相**：Export 只認當下的 Script，不與 Config 分頁比對、也不因兩者不同步而警告。手改 Script 後產出的碼就照手改的內容走。

自足性的具體要求：產碼（`CodeGenerator`）、Preview（`GroupBoxRenderer`）與 Copy（`ClipboardExporter`）**不得**再呼叫 `NamingHelper` 或 `LayoutMetrics`。所有識別字（欄位名、方法名、enum 型別名與成員名）與所有座標尺寸，都必須是 Script 裡已經寫死的字串與數字。它們只做「Script → 文字／控制項」的直譯。

### 4.2 格式

`Newtonsoft.Json` 序列化，`Formatting.Indented`，UTF-8。副檔名 `.gbscript.json`，預設檔名 `{BaseName}.gbscript.json`。

```json
{
  "SchemaVersion": 5,
  "Namespace": "CustomSetting",
  "BaseName": "General",
  "SectionName": "General",
  "SectionComment": "",
  "ControlClassName": "GeneralControl",
  "BinderClassName": "GeneralBinder",
  "SettingClassName": "General",
  "Layout": {
    "Pad": 10,
    "LabelGap": 10,
    "CtrlWidth": 160,
    "LabelHeight": 24,
    "RowMargin": 2,
    "TopMargin": 3,
    "ContentTop": 15,
    "LabelWidth": 107,
    "GroupBoxName": "gbxGeneral",
    "GroupBoxText": "General",
    "GroupBoxWidth": 297,
    "GroupBoxHeight": 127
  },
  "Fields": [
    {
      "KeyName": "lastMacAddress",
      "Kind": "Text",
      "PropertyName": "LastMacAddress",
      "LabelName": "lblLastMacAddress",
      "LabelText": "Last Mac Address",
      "ControlName": "txtLastMacAddress",
      "Description": "上次連線的網卡位址",
      "Content": "C0:18:50:91:34:73",
      "Min": null,
      "Max": null,
      "DecimalPlaces": 0,
      "EnumTypeName": null,
      "Options": null,
      "LabelBounds": { "X": 10, "Y": 16, "Width": 107, "Height": 24 },
      "ControlBounds": { "X": 127, "Y": 17, "Width": 160, "Height": 22 },
      "Visible": true,
      "ReadOnly": false
    },
    {
      "KeyName": "type",
      "Kind": "Enum",
      "PropertyName": "Type",
      "LabelName": "lblType",
      "LabelText": "Type",
      "ControlName": "cmbType",
      "Description": "連線型態 預設 mock",
      "Content": "mock",
      "Min": null,
      "Max": null,
      "DecimalPlaces": 0,
      "EnumTypeName": "GENERAL_TYPE",
      "Options": [
        { "Value": "mock", "Member": "Mock" },
        { "Value": "real", "Member": "Real" },
        { "Value": "sim",  "Member": "Sim"  }
      ],
      "LabelBounds": { "X": 10, "Y": 42, "Width": 107, "Height": 24 },
      "ControlBounds": { "X": 127, "Y": 44, "Width": 160, "Height": 20 },
      "Visible": true,
      "ReadOnly": false
    },
    {
      "KeyName": "hostCallLogLevel",
      "Kind": "Int",
      "PropertyName": "HostCallLogLevel",
      "LabelName": "lblHostCallLogLevel",
      "LabelText": "Host Call Log Level",
      "ControlName": "nudHostCallLogLevel",
      "Description": "記錄等級",
      "Content": "0",
      "Min": -2147483648.0,
      "Max": 2147483647.0,
      "DecimalPlaces": 0,
      "EnumTypeName": null,
      "Options": null,
      "LabelBounds": { "X": 10, "Y": 68, "Width": 107, "Height": 24 },
      "ControlBounds": { "X": 127, "Y": 69, "Width": 160, "Height": 22 },
      "Visible": true,
      "ReadOnly": false
    },
    {
      "KeyName": "Voltage_PA_min",
      "Kind": "Double",
      "PropertyName": "VoltagePAMin",
      "LabelName": "lblVoltagePAMin",
      "LabelText": "PA Minimum Voltage",
      "ControlName": "nudVoltagePAMin",
      "Description": "PA 最小電壓",
      "Content": "3.14",
      "Min": 0.0,
      "Max": 5.0,
      "DecimalPlaces": 2,
      "EnumTypeName": null,
      "Options": null,
      "LabelBounds": { "X": 10, "Y": 94, "Width": 107, "Height": 24 },
      "ControlBounds": { "X": 127, "Y": 95, "Width": 160, "Height": 22 },
      "Visible": true,
      "ReadOnly": false
    }
  ]
}
```

欄位語意：

| 欄位 | 說明 |
|---|---|
| `SchemaVersion` | 固定 `5`。載入時不符即擋下並 Log ERROR |
| `Namespace` / `BaseName` | 來自 Config 分頁 |
| `SectionName` / `SectionComment` | 只用於 GroupBox 文字與產碼註解 |
| `ControlClassName` / `BinderClassName` / `SettingClassName` | 已推導完的類別名。**改這裡就等於改產出的類別名**，Export 不會從 `BaseName` 重推 |
| `Layout.*` | 已算好的排版常數與尺寸，Preview 與 Designer 共用同一組數字。`ContentTop` 是標題帶佔掉的高度（跟著字型走） |
| `Fields[].Kind` | `Text` / `Int` / `Double` / `Bool` / `Enum` |
| `Fields[].PropertyName` | 控制項／Binder／POCO 的屬性名，也用來組 `{PropertyName}ValueChanged` 等成員名 |
| `Fields[].LabelName` / `ControlName` | Designer 產出的欄位名 |
| `Fields[].Options` | 僅 Enum 用。`Value` = ini 原字（給 Preview 下拉與 `Enum.Parse`），`Member` = 產出的 enum 成員名 |
| `Fields[].Content` | 一律存成字串，語意依 `Kind` 解讀。Enum 存 `Value`（非 `Member`） |
| `Fields[].Min` / `Max` | 僅 Int / Double 用，其餘為 `null`。Double 的無界側也寫 `null`（JSON 沒有 Infinity 字面值） |
| `Fields[].DecimalPlaces` | 僅 Double 用，其餘為 `0`。同時決定 NumericUpDown 的 `Increment` |
| `Fields[].Description` | 說明文字，來自註解結構的 `Description` 區塊，用於 tooltip 第二行與 POCO 屬性的 XML 註解 |
| `Fields[].*Bounds` | 絕對座標（相對 GroupBox 內部），Preview 與 Designer 都直接吃這組數字。`ControlBounds.Height` 是該控制項的**自然高度**，不是固定列高 |
| `Fields[].Visible` | `false` → Preview 不畫 Label 與控制項；Designer 兩者都輸出 `Visible = false`。排版在產 Script 時已跳過隱藏列（不佔位、Label 寬不計入），隱藏列的 `*Bounds` 只是佔位用的合法值 |
| `Fields[].ReadOnly` | `true` → 輸入控制項 `Enabled = false`（唯讀：看得到、改不了），Label 不動（tooltip 仍可用） |

`Visible`／`ReadOnly` **只管畫面**：POCO、控制項屬性與事件、Binder 不論值為何都照樣產生。
手改 Script 漏寫這兩個欄位時，`Visible` 視為 `true`、`ReadOnly` 視為 `false`。

不適用的欄位一律寫 `null`（不省略），讓手改的人一眼看得出有哪些格子可填。

> Script **不帶**候選值的逐項說明（`; Option:` 底下那些 `x: 說明`）。那是給人看的文件，
> 產碼用不到，留在 `KeyModel` 由 Update 原樣寫回即可。

### 4.3 UI（Config 分頁內的 Script 子分頁＋File 選單）

Script 顯示在 **Config 分頁裡的子分頁**，與屬性編輯畫面並列：

```
┌ Config ┬ Preview ┐
│ ┌ Editor ┬ Script ┐                  │
│ │ ┌─────────────────────────────────┐│
│ │ │ (唯讀多行文字框 txtScript，     ││
│ │ │  等寬字型，顯示當下 Script JSON)││
│ │ └─────────────────────────────────┘│
│ └────────────────────────────────────┘
│                             [Update] │
```

Load／Save 在主選單 **File**：`File ▸ Load Script`（`tsmiLoadScript`）、`File ▸ Save Script`（`tsmiSaveScript`）。

- `txtScript` **唯讀**。要手動調整就 Save Script → 用外部編輯器改 → Load Script。
- **Load Script**：`OpenFileDialog` → 反序列化 → 跑 4.4 驗證 → 通過才成為當下 Script，填入 `txtScript`、依它重畫 Preview、Log 一筆。失敗則保留原本的 Script，Log ERROR。
- **Save Script**：`SaveFileDialog`（預設檔名 `{BaseName}.gbscript.json`）→ 把當下 Script 寫檔。尚無 Script 時選單項目置灰。
- 載入的 Script **不回寫 Config 分頁**。兩邊不同步是預期行為，不警告。

### 4.4 Script 驗證

Rendering 產出 Script 後、載入時、Export 前各跑一次，任一條不過就擋下並逐條 Log ERROR：

- `SchemaVersion` 不等於 5
- `Namespace` / `BaseName` / `ControlClassName` / `BinderClassName` / `SettingClassName` 空白或非合法 C# 識別字
- `Fields` 為空
- 任一 `Field` 的 `PropertyName` / `LabelName` / `ControlName` 空白或非合法識別字
- `LabelName` / `ControlName` / `PropertyName` 在整份 Script 內重複
- `PropertyName`、`{PropertyName}ValueChanged`、`On{PropertyName}ValueChanged` 與 `UserControl` 的 public／protected 成員同名（例：`Name`、`Text`、`Size`）
- `PropertyName` 與 Binder／POCO 成員（`Setting`、`PushToView`、`PullFromView`、`Copy`、`_view`、`_setting`、`object` 的成員）或 `System` 同名，或與三個類別名之一相同
- 產出成員名彼此重複（例：key `A` 與 `GetA`）
- `Kind` 不是 `Text` / `Int` / `Double` / `Bool` / `Enum` 五種之一
- `Kind=Enum` 但 `Options` 空、或 `EnumTypeName` 非合法識別字、或任一 `Member` 非合法識別字、或 `Member` 重複、或 `Content` 不在 `Options` 的 `Value` 之中
- `Kind=Int` 但 `Min > Max`、或 `Content` 非合法 int、或 `Content` 不在 `[Min, Max]` 內
- `Kind=Double` 但 `Min > Max`、或 `Content` 非合法數值、或 `Content` 不在 `[Min, Max]` 內、或 `DecimalPlaces` 不在 `[0, 15]`
- `Kind=Bool` 但 `Content` 無法轉成 bool

`Min` / `Max` 為 `null` 代表該側無界，不算錯。

> 這組驗證假設 Script 可能是人手改過的，因此比屬性表那組更嚴（多了識別字合法性與重名檢查）。

---

## 5. Rendering（由 Analysis／Update 觸發）

沒有獨立按鈕，由 Analysis 尾端與 Update 呼叫 `RunRendering(false)`。回傳值表示有沒有產出新的 Script——Update 靠它決定要不要反寫與重設比較基準。

**流程**：檢查屬性表沒有紅底欄位 → 檢查 `BaseName` 是合法識別字 → 產生 Script → 跑 4.4 驗證 → 填入 `txtScript` → 依 Script 重畫 Preview。
**不切分頁**（`RunRendering` 的 `switchTab` 參數恆為 `false`）。

- 尚未 Analysis、屬性表有紅底欄位（逐一 Log 錯誤訊息）、`BaseName` 非法、Script 驗證不過，都擋下並 Log ERROR，不動 Script 也不動 Preview。
- `pnlPreview.Controls.Clear()` 後重畫，重跑不疊圖。
- **Preview 一律從 Script 畫**，不直接讀屬性表。這等於順便驗證了 Script 的自足性：Preview 畫得出來，代表 Script 裡的資訊足夠。
- 建立**可互動的真控制項**（可打字、可下拉、可 hover 看 tooltip）。改動不回寫屬性表、也不回寫 Script。
- GroupBox 的 `Name` / `Text` / 尺寸取自 `Layout`；每個 Label 與控制項的位置取自 `*Bounds`。
- 每列：Label（右對齊）+ 對應輸入控制項。
- Label.Text 直接取 `LabelText`（產 Script 時已由 camelCase 拆詞完成，`lastMacAddress` → `Last Mac Address`）。
- **Bool**：保留 Label，CheckBox 本身 `Text = ""`（純勾選方塊），排版與其他列對齊。
- **Anchor**：輸入控制項一律 `Top | Left | Right`，跟著 GroupBox 變寬；Label 維持預設，不動。
  Anchor **必須在 `Location`/`Size` 之後設**，版面引擎才會以 Script 給的邊界算錨點距離。
  Preview 上的 GroupBox 本身不 Dock，維持 Script 給的尺寸。

### Label tooltip

共用一個 `ToolTip` 元件，滑鼠移入 Label 時顯示：

```
Key Name: {Field.KeyName}
Description: {Field.Description}
```

`Description` 為空時只留 `Key Name:` 那一行。

### 尺寸（產 Script 時算，Script 之後只是查表）

排版有兩條硬規則：

1. **UserControl 與 GroupBox 完全貼齊** —— `GroupBox.Location = (0,0)`、`GroupBox.Padding = (0,0,0,0)`、`UserControl.Size = GroupBox.Size`。
2. **GroupBox 外框線到內容留 10px** —— 套用於左、右、下三邊。上緣是例外，見下方說明。

```
Pad = 10; LabelGap = 10; CtrlWidth = 160; LabelHeight = 24
MinRowPitch = 26; MinCtrlGap = 2; TopMargin = 3; LabelSlack = 8

LabelWidth   = max(MeasureText(每個 LabelText)) + LabelSlack
ContentTop   = GroupBox.DisplayRectangle.Top          ← 量出來的，預設字型下為 15
CtrlLeft     = Pad + LabelWidth + LabelGap
CtrlHeight[i]= 該控制項在該字型下的自然高度            ← 量出來的，見下表

MaxH         = max(可見列的 CtrlHeight)
RowPitch     = max(MinRowPitch, MaxH + MinCtrlGap)      ← 整個 GroupBox 共用的固定列距

第 0 列 Label.Y = ContentTop + TopMargin - 2 + max(0, (MaxH - LabelHeight + 1) / 2)
第 i 列 Label.Y = 第(i-1)列 Label.Y + RowPitch
第 i 列 Label   = (Pad, Label.Y, LabelWidth, LabelHeight)
第 i 列 Ctrl    = (CtrlLeft, Label.Y + LabelHeight/2 - CtrlHeight[i]/2, CtrlWidth, CtrlHeight[i])

GroupBox.Width  = CtrlLeft + CtrlWidth + Pad
GroupBox.Height = 最後一列 Ctrl 的 bottom + Pad
```

算完就寫進 Script 的 `Layout` 與各 Field 的 `*Bounds`；Preview 與 Export 都只讀那些數字，不重算。

#### 控制項高度一律用量的，不能寫死

| 型別 | 控制項 | 預設字型下的自然高度 |
|---|---|---|
| Text | TextBox | 22 |
| Int | NumericUpDown | 22 |
| Double | NumericUpDown | 22 |
| Enum | ComboBox | 20 |
| Bool | CheckBox | 24 |

TextBox / ComboBox / NumericUpDown 會依字型自行決定高度，**外部指定的 `Height` 會被直接忽略**。
寫死固定高度只會讓腳本裡的數字與畫面實況對不上。
列距仍是定值：各列 Label 以同一個 `RowPitch` 往下排，控制項再對齊同列 Label 的中線；只有最高的控制項加上 `MinCtrlGap` 超過 `MinRowPitch` 時（例如字型放大），列距才加大。
Script 的 `Layout.RowMargin` 記錄的是 `RowPitch - LabelHeight`，也就是相鄰兩列 Label 之間的空隙。

CheckBox 是唯一需要額外處理的：它的 `AutoSize` 預設為 `true`，不關掉就會忽略指定的高度。

#### 為什麼上緣用 `TopMargin = 3` 而不是 `Pad = 10`

`ContentTop` 已經在標題帶之下（預設字型下標題帶佔 15px），內容區頂端本身就離外框線有一段距離。
上緣再留 10px 會讓標題與第一列之間過鬆，所以改用 WinForms 慣用的 `Margin.Top = 3`。
下、左、右三邊沒有這個問題，維持 10px。

> **`LabelSlack` 為何存在**：`TextRenderer.MeasureText` 回傳的寬度比 Label 實際排版所需略窄，
> 差幾個像素就會讓「Host Call Log Level」這種長標籤折成兩行。多留一點寬度把它擋掉。

預期外觀：

```
+General----------------------+
|   Last Mac Address [C0:18:5]|
|     Recent Version [1.0.0.9]|
|               Type [mock  v]|
| Host Call Log Level[  0  ^v]|
|        Enable Trace [ ]     |
+-----------------------------+
```

---

## 6. Export（btnExport）

按鈕在 **Preview 分頁工具列的右側**（左側是 Copy）。兩顆都是對「下方看到的那個 GroupBox」動作，擺在一起。

**流程**：取當下 Script → 跑 4.4 驗證 → **確認視窗列出將輸出的內容** → `FolderSelectDialog` 選目錄 →
若有同名檔則 `MessageBox` 列出並問是否覆寫 → 寫四個檔（UTF-8 含 BOM）→ Log。

- 尚無 Script（沒 Analysis 過、也沒 Load 過）→ 擋下並 Log `ERROR no script; press Analysis or load a script first`。
- Script 驗證不過 → 逐條 Log ERROR，再 Log `Export aborted`。
- 確認視窗按「取消」、選目錄取消 → Log `Export cancelled`；拒絕覆寫 → Log `Export cancelled (overwrite declined)`。
- **不讀屬性表、不讀 ini、不看 Preview**。
- 選目錄用 `FolderSelectDialog`（Vista 風格的 `IFileOpenDialog` + `FOS_PICKFOLDERS`），可以直接貼路徑。

### 輸出確認視窗

`MessageBox`（`OKCancel`、Information 圖示，標題 `Export`），在選目錄**之前**跳出，內容全部取自 Script：

```
將依目前的 Script 輸出以下 4 個檔案：

• GeneralControl.cs
    UserControl GeneralControl（屬性與變更事件）
• GeneralControl.Designer.cs
    版面配置（InitializeComponent）
• General.cs
    enum GENERAL_TYPE、General（POCO）
• GeneralBinder.cs
    GeneralBinder

Namespace：CustomSetting
欄位數：5

按「確定」後選擇輸出資料夾。
```

- `{SettingClassName}.cs` 那一行的 `enum ...` 只在有 Enum 欄位時出現，多個 enum 以逗號分隔。
- 檔名與類別名一律走 `CodeGenerator.*FileName` 與 Script 欄位，與實際寫出的檔案保證一致。

### 產出四檔

檔名與類別名一律取自 Script（`ControlClassName` 等），不從 `BaseName` 重推：

```
{ControlClassName}.cs           class {ControlClassName} : UserControl（屬性 + 變更事件）
{ControlClassName}.Designer.cs  InitializeComponent()（版面；內部 GroupBox 欄位取 Layout.GroupBoxName）
{SettingClassName}.cs           enum {EnumTypeName} / class {SettingClassName} (POCO)
{BinderClassName}.cs            class {BinderClassName}
```

### Designer 版面的伸縮

- GroupBox：`Dock = Fill`（另寫 `Location = (0,0)`、`Padding = 0`、`Size` = Script 尺寸），UserControl 被宿主拉大時 GroupBox 跟著填滿。
- 輸入控制項：`Anchor = Top | Left | Right`，跟著 GroupBox 變寬；Label 不設 Anchor，維持原位。
- 產出的 Designer 依 Visual Studio 慣例把 `Anchor` 寫在該控制項區段的最前面；整段包在 `SuspendLayout`／`ResumeLayout` 之間。
  Preview 與 Copy 是在執行期逐一設屬性，所以那兩邊才需要「Anchor 晚於 Location/Size」。

### 命名推導（在 Rendering 產 Script 那一步做完）

Config 分頁提供 `BaseName` 一欄（預設 `PascalCase(Section)`），產 Script 時由它推導後寫死進 Script：

| 角色 | 樣式 | 例（Section=General） | Script 欄位 |
|---|---|---|---|
| UserControl | `{Base}Control` | `GeneralControl` | `ControlClassName` |
| POCO | `{Base}` | `General` | `SettingClassName` |
| Binder | `{Base}Binder` | `GeneralBinder` | `BinderClassName` |
| enum | `{BASE}_{KEY}`（UPPER_SNAKE） | `GENERAL_TYPE` | `Fields[].EnumTypeName` |

### 識別字命名規則（與既有 `MainForm` 一致）

- 控制項欄位：型別前綴 + PascalCase → `lblLastMacAddress` / `txtLastMacAddress` / `nudHostCallLogLevel` / `cmbType` / `chkEnableTrace` / `gbxGeneral`
- 私有資料欄位：`_camelCase` → `_setting`、`_view`
- 公開成員：PascalCase
- ini key 含非法識別字字元時清成合法識別字，Log 記一筆

以上都在**產 Script 時**完成；Script 之後這些名字就是字面值，手改 Script 即可覆寫。

### enum 規則

`Fields[].Options[].Member` 預設 PascalCase（`Mock`/`Real`/`Sim`）；ini → enum 用 `Enum.Parse(type, s, ignoreCase: true)`。

> **已知取捨**：反向 `ToString()` 會把 `mock` 寫成 `Mock`。產出的碼沒有寫回 ini 的路徑，所以不影響；若要寫回 ini，需另外把 `Member` 對回 `Value`。

### 執行緒安全

所有對 UI 元件的讀寫都走 `InvokeRequired` / `Invoke` 遞迴自呼叫的固定結構，**逐 Field 一組 private `Set{PropertyName}` / `Get{PropertyName}`**，且**一律用 `Action` + 局部變數捱回**（不用 `Func`）。控制項欄位維持 `private`，**不改 `internal`**。寫入控制項接不住的值（數值超出範圍、NaN、未定義的列舉）時先拋 `ArgumentOutOfRangeException`。

### UserControl 對外介面

逐欄位一個公開屬性與 `{PropertyName}ValueChanged` 事件（`EventHandler<T>`），`protected virtual On{PropertyName}ValueChanged`。控制項**不認識 Binder**，可單獨使用（需要 `{SettingClassName}.cs` 提供 enum）。

宿主用法：

```csharp
ctrl.Type = GENERAL_TYPE.Real;            // 單一 Key
var binder = new GeneralBinder(ctrl);
var s = binder.Setting;                   // 整組（複本）
```

### Binder 內容

持有 `_view` 與 `_setting`（畫面的鏡像）：

- 建構子檢查 null、訂閱所有 `…ValueChanged`、從畫面讀一次。
- `Setting`：取得複本；指定時推到畫面，任一欄位被拒絕就還原成指定前的值並拋出，最後一律從畫面讀回；指定 `null` 拋 `ArgumentNullException`。
- 逐欄屬性：讀 `_setting`；寫入時先寫畫面再從畫面讀回。

完整範例見 `GroupBoxStyleGuide.md` Step 7、Step 8。

**不產 `ResultData`、不做 BackColor 成敗上色。**

---

## 7. Log

- 格式：`$"[{timeStamp:yyyy-MM-dd HH:mm:ss.fff}]\t{line}"`
- **只寫 `rtxLogBox`**，不寫檔。

範例：

```
[2026-08-21 14:03:11.482]	Analysis start
[2026-08-21 14:03:11.495]	Section: General (5 keys)
[2026-08-21 14:03:11.496]	WARN ignored section: Network
[2026-08-21 14:03:11.497]	Analysis done
[2026-08-21 14:03:20.113]	Rendering start
[2026-08-21 14:03:20.140]	Script built: 5 fields, GroupBox 310x176
[2026-08-21 14:03:20.155]	Rendering done
[2026-08-21 14:04:02.008]	Script loaded: D:\tmp\General.gbscript.json (5 fields)
[2026-08-21 14:04:31.771]	Export start (from script)
[2026-08-21 14:04:35.902]	Wrote D:\out\GeneralControl.cs
[2026-08-21 14:04:35.904]	Wrote D:\out\GeneralControl.Designer.cs
[2026-08-21 14:04:35.906]	Wrote D:\out\General.cs
[2026-08-21 14:04:35.906]	Wrote D:\out\GeneralBinder.cs
[2026-08-21 14:04:35.907]	Export done
```

Rendering 由 Analysis 自動觸發，所以 `Rendering start` / `Rendering done` 會緊接在 `Analysis done` 之後出現。

---

## 8. 主視窗版面

視窗標題與 `lblTitle` 皆為 `GroupBox Generator`，套用 `Resources\GroupBoxGenerator.ico`。

```
File  View
┌─ 左：來源 ───────────────┐┌─ 右：結果 ─────────────────────────────┐
│ [Analysis]               ││ ┌ Config ┬ Preview ┐                   │
│ txtTextContent           ││ │ ┌ Editor ┬ Script ┐                 │
│ （Consolas 9，可編輯；   ││ │ │ Section   [General       ] (唯讀)  │
│   Update 會把反寫結果    ││ │ │ Namespace [CustomSetting ]         │
│   放回這裡）             ││ │ │ BaseName  [General       ]         │
│                          ││ │ │ Comment   [              ]         │
│                          ││ │ │ Keys        | KeyName [type      ] │
│                          ││ │ │ [lstKeyList]| Type    [Enum    v ] │
│                          ││ │ └──────────────────────────────────┘ │
│                          ││ │                            [Update]  │
└──────────────────────────┘└───────────────────────────────────────┘
                         rtxLogBox
```

Preview 分頁：

```
┌ Config ┬ Preview ┐
│ [Copy]                       [Export] │
│ ┌ pnlPreview ─────────────────────────┐│
│ │ GroupBox 畫在這裡（可捲動）         ││
│ └─────────────────────────────────────┘│
```

- `tabAnalysisResult` 分頁順序：`tpgConfig` / `tpgPreview`。
- `tpgConfig` 內的子分頁順序：`tpgEditor`（屬性編輯）/ `tpgScript`（唯讀 JSON）。
- 主選單：`File`（Load Script / Save Script）、`View`（版面方向與子面板模式）。

### 控制項命名

**不留 `tabPage1` / `splitContainer1` 這類預設名。** 版面靠名字讀，預設名等於沒有名字。

前綴沿用專案既有慣例：

| 前綴 | 型別 | 前綴 | 型別 |
|---|---|---|---|
| `tlp` | TableLayoutPanel | `tpg` | TabPage |
| `pnl` | Panel | `spl` | SplitContainer |
| `tab` | TabControl | `tss` | ToolStripSeparator |
| `txt` | TextBox | `lbl` | Label |
| `cmb` | ComboBox | `chk` | CheckBox |
| `flp` | FlowLayoutPanel | `tip` | ToolTip |

屬性表的 Label 與編輯控制項一律帶 `Prop` 前綴（`lblPropName`／`txtPropName`），與上方 Section 區的 `lblBaseName`／`txtBaseName` 分開，
也不會讓 `txtPropName` 被誤看成 Section 名稱。

完整結構：

```
msMenu
├─ tsmiFile ─ tsmiLoadScript / tsmiSaveScript
└─ tsmiView ─ tsmiLayoutSetting ─ tssOrientation / tsmiLayoutHorizontal / tsmiLayoutVertical
                                  / tssSubPanelMode / tsmiSubPanelHidden / tsmiSubPanelDocked / tsmiSubPanelFloating
tlpMain
├─ pnlHead ─ lblTitle
└─ splBody
   ├─ pnlExecuteZone
   │  └─ splWorkspace                        左＝來源，右＝結果
   │     ├─ tlpSource                        第 0 列工具列（35px），第 1 列 ini 文字
   │     │  ├─ flpSourceTools ─ btnAnalysis
   │     │  └─ txtTextContent                ini 原文，可編輯；Update 反寫回這裡
   │     └─ tabAnalysisResult                 有 model 或 Script 才啟用（第 11 節）
   │        ├─ tpgConfig ─ tlpConfigPage                              第 0 列子分頁，第 1 列工具列（35px）
   │        │             ├─ tabConfigView
   │        │             │  ├─ tpgEditor ─ tlpConfigBody ─ (Section/Namespace/BaseName/Comment)
   │        │             │  │                           └─ tlpKeyProperty ─ lstKeyList / pnlValueProperty ─ tlpValueProperty
   │        │             │  │                                lblPropXxx + txtPropKeyName / txtPropName / cmbPropType / txtPropOptions
   │        │             │  │                                / txtPropMin / txtPropMax / pnlPropContent（txtPropContent／cmbPropContent／chkPropContent）
   │        │             │  │                                / txtPropDescription / chkPropVisible / chkPropReadOnly
   │        │             │  └─ tpgScript ─ txtScript
   │        │             └─ flpConfigTools ─ btnUpdate              （靠右）
   │        └─ tpgPreview ─ tlpPreviewBody                            第 0 列兩欄工具列，第 1 列跨欄
   │                      ├─ flpPreviewTools ─ btnCopy              （左）
   │                      ├─ flpExportTools ─ btnExport              （右）
   │                      └─ pnlPreview      ← GroupBox 畫在這裡
   └─ pnlInformation ─ rtxLogBox
```

分頁內部的版面容器叫 `tlpConfigBody` / `tlpPreviewBody` 而不是 `tlpConfig` / `tlpPreview`——
後者與分頁本身的 `tpgConfig` / `tpgPreview` 只差一兩個字母，讀起來太容易看錯。

`Preview` 分頁自己帶一條工具列，`btnCopy`（左）與 `btnExport`（右）都放在那裡：它們處理的就是下方
`pnlPreview` 裡看到的那個 GroupBox，擺在一起比擺在共用動作列上直觀。`btnUpdate` 則放在 Config 分頁底部，
它套用的是上方屬性表的內容。

`tpgConfig` 的外層容器叫 `tlpConfigPage`、子分頁的 TabControl 叫 `tabConfigView`，同樣是為了不跟 `tpgConfig` / `tlpConfigBody` 混淆。

功能表的兩條分隔線依「它隔開了什麼」命名：`tssOrientation`（其後是版面方向）、
`tssSubPanelMode`（其後是子面板模式）。

> 欄位名與 `Name` 屬性字串必須一致。兩者對不起來時，設計工具顯示的是 `Name`、
> 程式碼用的是欄位名，追起版面來會一直對不上。

---

## 9. Update（btnUpdate，Config 分頁底部）

**流程**：重跑 Rendering（`RunRendering(false)`）→ 成功才把 Config 分頁當下內容反寫成 ini 文字、放回 `txtTextContent`
→ 以此重設比較基準（第 11 節）→ Log `Update done: {n} keys`。

- 尚未按過 Analysis（`_model` 為 `null`）→ 擋下並 Log ERROR。
- 屬性表還有紅底欄位 → 逐一 Log 錯誤後擋下，不寫任何東西。
- Rendering 被擋下（`BaseName` 非法、Script 驗證不過）→ Log `Update aborted`；`txtTextContent` 與比較基準都不動，按鈕維持可用。
  **先 Rendering、成功才反寫**，兩邊才不會一邊更新了、另一邊沒有。
- 來源是 **`SectionModel`，不是 Script**。反寫是 Analysis 的反向，兩者對稱；
  而且候選值的逐項說明只存在 `SectionModel` 裡，繞經 Script 就會掉。
- 反寫會**覆蓋** `txtTextContent` 原本的文字（包含無結構註解的寫法），換成結構化註解的格式。

### 輸出格式

Section 註解在 `[Name]` 之前；每個 Key 前面接一段結構化註解（格式與輸出條件見第 1 節），
Key 與 Key 之間空一行，`=` 兩側各留一個空白：

```ini
[Meter]

; Name: PA Minimum Voltage
; Description:
;   PA 最小電壓
;   量測下限
; Type: Double
; Min: 0
; Max: 5
Voltage_PA_min = 3.14

; Name: Station
; Description:
;   工站別
; Type: Enum
; Option: {FCT|RUNIN|AFT}
;   FCT: 功能測試
;   RUNIN: 老化
;   AFT: 最終測試
station = FCT

; Name: Retry Count
; Type: Int
; Min: 1
; Max: 10
retry = 3
```

### 穩定性

`反寫 → Analysis → 反寫` 的第二次產物必須與第一次**逐字相同**。這是自動測試的一條硬檢查：
只要 Analysis 少讀了某個區塊、或反寫少寫了某個區塊，兩次輸出就會不一樣。
實務上這代表：Update 之後馬上再 Analysis，得到的 Config 分頁與 Update 前一致。

---

## 10. Copy（btnCopy，Preview 分頁工具列左側）

**流程**：取當下 Script → 建控制項樹 → 放上剪貼簿 → 氣泡提示「已複製」→ Log。

- 尚無 Script → 擋下並 Log `ERROR no script; press Analysis or load a script first`。
- 剪貼簿被別的行程鎖住（`ExternalException`）等失敗 → Log `ERROR copy failed: ...`，不讓程式掛掉。
- **只讀 Script**，不去撈 Preview 分頁上那個活的實例——Script 才是唯一真相。
- 氣泡提示用**獨立**的 `tipCopied`（`IsBalloon = true`）。不能直接改 `tipKeyInfo`，那會連帶把 Label 的
  tooltip 也變成氣泡。

### 剪貼簿格式

用設計工具自己的格式 `CF_DESIGNERCOMPONENTS_V2`，內容是 `ComponentSerializationService` 產出的序列化資料。

**這裡有個坑**：這組 API 表面上可以直接 `new CodeDomComponentSerializationService()` 拿來用，實際上不行——

1. 無參數建構會把 provider 存成 `null`，而 `SerializationStore.Close()` 沒對它做 null 檢查，直接 `NullReferenceException`。
2. 就算塞一個什麼都不給的 provider 讓它跑完，**屬性完全不會被序列化**——產出的只是「建一個 GroupBox」這種空殼，
   座標、尺寸、文字、候選項目全丟。屬性是靠設計工具主機的變更通知累積下來的。

所以實作必須真的開一個離線的設計工具主機：`DesignSurface.BeginLoad(typeof(UserControl))` →
`IDesignerHost.CreateComponent` 建元件 → 透過 `TypeDescriptor` 設屬性 → 用
`new CodeDomComponentSerializationService(surface)` 序列化。控制項名稱取自 `ISite.Name`，
所以元件一定要由主機建立，不能自己 `new`。

### 控制項樹怎麼來

先用 `GroupBoxRenderer.Build` 畫一份離線的樹當範本，再把屬性抄到主機建的元件上。
這樣 Preview 與 Copy 出來的東西保證一致，不必維護第二套建構邏輯。

抄屬性走**白名單**且**順序有意義**：

```
AutoSize → Text → TextAlign → Padding → DropDownStyle → FormattingEnabled
→ Checked → CheckState → DecimalPlaces → Increment → Minimum → Maximum → Value
→ Location → Size → Anchor → Enabled → Visible
```

`AutoSize` 必須早於 `Size`（不然尺寸被自動縮放蓋掉），`Minimum`/`Maximum` 必須早於 `Value`（不然初始值被夾掉），
`Anchor` 必須晚於 `Location`/`Size`（先有邊界才算得出錨點距離）。
`Enabled`／`Visible` 會被設計工具遮蔽（shadow）：貼上後畫面上照樣顯示、可點選，序列化時寫出設定的值。
用白名單而不是「全部 `ShouldSerialize` 的屬性」：後者會連 `Font` 這類不該跟著跑的東西一起搬走。

白名單包含 `Anchor`：輸入控制項的 `Top | Left | Right` 要跟著貼進設計工具，
與 Preview、產出的 Designer 一致。`Dock` **不在**白名單內（範本來自 Preview，Preview 不設 Dock），
所以貼上的 GroupBox 維持 Script 給的尺寸；`Dock = Fill` 只出現在 Export 產出的 Designer 裡。

`ComboBox.Items` 是唯讀的集合屬性，只能直接往裡面加，加完要自己發 `IComponentChangeService` 通知，
否則設計工具不知道它變了，序列化時就不會寫出來。

### 已知限制

`ComboBox.SelectedIndex` 的 `DesignerSerializationVisibility` 是 `Hidden`，不會進剪貼簿。
貼進設計工具後下拉框是未選取狀態，要自己選一次。

### 可驗證到哪裡

序列化 → 反序列化的來回一致（名稱、座標、尺寸、文字、父子階層、候選項目、NumericUpDown 的
小數位與範圍）可以自動驗。**能不能真的貼進 Visual Studio 的設計工具畫面只能人工確認**——
那取決於 VS 端的反序列化實作，不是公開契約。

---

## 11. 按鈕啟用規則（依內容有沒有改變）

按鈕依內容與基準的比較決定是否可用，全部集中在 `MainForm.UpdateCommandState()`：

| 控制項 | 啟用條件 |
|---|---|
| `tabAnalysisResult` | `_model != null` **或** `_script != null` |
| `btnAnalysis` | `txtTextContent` 與上一次 Analysis／Update 時的內容**不同** |
| `btnUpdate` | 有 model，且下列任一成立：<br>• `_awaitingFirstUpdate`：Analysis 成功後尚未 Update 過<br>• `HasPendingChanges()`：model 反寫的 ini 文字（含 Section 註解）、`Namespace`、`BaseName` 任一與基準不同 |

狀態走一遍：

| 時機 | tabAnalysisResult | btnAnalysis | btnUpdate |
|---|---|---|---|
| 剛啟動（`txtTextContent` 空白） | 停用 | 停用 | 停用 |
| 在 `txtTextContent` 貼入 ini | 停用 | **可用** | 停用 |
| 按 Analysis 成功 | **可用** | 停用 | **可用**（尚未 Update 過） |
| 按 Update 成功 | 可用 | 停用 | 停用 |
| 在屬性表改了值／Type、改 Section 註解，或改 Namespace／BaseName | 可用 | 停用 | **可用** |
| 又改回原值 | 可用 | 停用 | 停用 |
| 又去改 `txtTextContent` | 可用 | **可用** | 依屬性表而定 |
| Analysis 失敗（解析不出 Section） | 停用（Script 一併清掉） | 停用（同一份文字再分析也是失敗） | 停用 |
| 沒 Analysis，直接 File ▸ Load Script | **可用**（Editor 是空的） | 依 `txtTextContent` 而定 | 停用 |

**比較基準**（`ResetChangeBaseline`）在 Analysis 結束（成功或失敗）與 Update 成功時重設：記下當下的 `txtTextContent`、
`IniWriter.Write(_model)`、`Namespace`、`BaseName`。

- **比內容，不記旗標**：改回原值按鈕就會自己變回停用。唯一的例外是 `_awaitingFirstUpdate`：Analysis 成功時設起、
  Update 成功或下一次 Analysis 開始時清掉。它**不算進 `HasPendingChanges()`**——那是「放棄修改」警告的依據，
  只分析過、沒動任何欄位就重新 Analysis，不該跳警告。
- **btnUpdate 以 `IniWriter.Write` 的產物比較**，而不是逐欄比 `KeyModel`：反寫不會寫出的欄位
  （例如非 Enum 時的 Options、非數值型別的 Min/Max）對 Script 也沒有影響，改了也不該讓按鈕亮起來。
- **Namespace／BaseName 也算**：它們不在 ini 裡，但會改變產出的 Script，而 Update 是讓它們生效的唯一途徑。
- **一改就算**：屬性表與 `txtSectionComment` 的每個控制項一改就寫回 model（第 3 節「寫回時機」），按鈕立刻反映。
- **紅底不影響啟用**：有紅底欄位時 btnUpdate 照樣可用，按下去才 Log ERROR 擋下——按鈕只回答「有沒有改」，不回答「改得對不對」。
- 重新整理的時機：建構子、`txtTextContent`／`txtNamespace`／`txtBaseName`／`txtSectionComment` 的 `TextChanged`、
  屬性表各控制項的變更事件、`RefreshRows` 結束、Analysis、Update、`SetScript`（Rendering 或 Load Script）。

---

## 附錄：設計決策

| 議題 | 決定 | 理由 |
|---|---|---|
| Export 輸出 | 四檔：`{Base}Control.cs` + `.Designer.cs` + `{Base}.cs` + `{Base}Binder.cs` | 直接加進 WinForms 專案即可用，Visual Studio 設計工具能開啟 |
| UserControl 基底 | `UserControl`，內含一個 GroupBox | 宿主整塊放置、可 Dock；GroupBox 負責標題與外框 |
| UserControl 對外 | 公開屬性與 `{X}ValueChanged` 事件 | 屬性自帶跨執行緒處理；控制項不依賴 Binder，可單獨使用 |
| 成員撞名 | 驗證時擋下，不自動改名 | 由使用者在腳本裡決定名稱 |
| 控制項可見度 | `private` | 外部只能經由屬性存取，執行緒安全有保證 |
| Invoke 讀值寫法 | `Action` + 局部變數 | 讀、寫兩種方法的結構一致 |
| Binder 取得控制項 | 不取，只用 UserControl 的屬性與事件 | Binder 不碰控制項，與畫面解耦 |
| Enum 候選來源 | 註解（結構化 `Option:` 或 `{a\|b\|c}`），可在屬性表手動增刪改 | 註解寫不全時仍能在工具內補齊 |
| enum 成員大小寫 | PascalCase，`Enum.Parse(..., ignoreCase: true)` 讀回 | 符合 C# 命名慣例，又能讀 ini 的原字 |
| Label 文字 | `; Name:`；沒寫則由 key 拆詞加空格 | 顯示名可自訂，沒寫也有可讀的預設 |
| Bool 渲染 | 保留 Label，CheckBox 不帶文字 | 與其他列的 Label／控制項對齊 |
| Bool 推斷 | 只認 true/false/yes/no | `0`/`1` 留給 Int，等級值才推得出 Int |
| Double 推斷 | 排在 Int 之後 | 整數值不會變成帶小數的框 |
| 多 Section | 取第一個，其餘 Log 警告 | 不擋流程 |
| Log | 只寫 `rtxLogBox` | 工具型程式，畫面上看得到就夠 |
| Script 格式 | JSON（`Newtonsoft.Json`） | 可讀、可用任何編輯器手改 |
| Script 自足 | 識別字、座標、enum 成員全部推導完寫死 | 手上只有 Script 就能產碼；手改 Script 即生效 |
| Script 與 Config 分頁不一致 | Script 為唯一真相，不比對、不警告 | 手改 Script 是正當用法 |
| Script 手動調整 | `txtScript` 唯讀；Save → 外部編輯器 → Load | 載入時一定經過驗證 |
| Script 驗證強度 | 比屬性表更嚴（加識別字合法性與重名檢查） | Script 可能被人手改 |
| 命名與排版工具的使用者 | `NamingHelper`／`LayoutMetrics` 只在產 Script 的那一步用（另有 Analysis 的顯示名、驗證的識別字檢查） | Export／Preview／Copy 只直譯 Script，保證自足 |
| Preview 資料來源 | 從 Script 畫 | 順便驗證 Script 自足：畫得出來代表資訊足夠 |
| Preview 性質 | 可互動的真控制項，改動不回寫 | 能實際操作看效果，又不污染資料 |
| 控制項高度 | 逐一量自然高度寫進 Script | TextBox／ComboBox／NumericUpDown 會忽略外部指定的高度 |
| 列距 | 固定 `max(MinRowPitch(26), 最高控制項 + MinCtrlGap(2))` | 控制項高度不一，以 Label 排出等距的列，控制項再對齊中線 |
| Label 對齊 | 與同列控制項共用中線 | 不同高度的控制項也能對齊 |
| UserControl 與 GroupBox | 完全貼齊（`(0,0)` + `Padding 0` + 同尺寸） | 宿主看到的大小就是 GroupBox 的大小 |
| 外框到內容距離 | 左右下 10px；上緣 `Margin.Top = 3` | 標題帶下方已有距離，再留 10px 會過鬆 |
| 輸入控制項伸縮 | `Anchor = Top \| Left \| Right`，Preview／Designer／Copy 三邊一致；Label 不設 | 宿主拉寬時欄位跟著變寬 |
| 產出的 GroupBox | `Dock = Fill` | 填滿 UserControl |
| ini 註解結構 | `Name` / `Description` / `Type` / `Option`(+子項) / `Min` / `Max` / `Visible` / `ReadOnly` | 描述一個欄位所需的全部資訊 |
| 註解結構方向 | 雙向：Analysis 優先解析、Update 產出 | 手動改過的型別與範圍不會在下一次 Analysis 被值推斷蓋掉 |
| Option 逐項說明 | 只存 `KeyModel`，Update 原樣寫回 | 產碼用不到，但不能在工具裡繞一圈就弄丟 |
| Update 輸出 | 反寫回 `txtTextContent` | ini 文字是唯一來源，改完即可複製帶走 |
| Update 順序 | 先 Rendering，成功才反寫並重設基準 | 兩邊不會一邊更新了、另一邊沒有 |
| 適用性規則 | 集中在 `KindRules` | 屬性表、Update 反寫、驗證共用同一套 |
| 不適用的欄位 | 隱藏整列 | 說得清「這個型別沒有這個概念」 |
| Double 的控制項 | NumericUpDown + `DecimalPlaces` | 與 Int 同一種操作方式 |
| Double 小數位數 | 由值的字面值推，1–6 位 | 不必多一個欄位讓人填 |
| Double 無界值 | model 用 `±Infinity`，Script 寫 `null`，控制項用 `1e15` | JSON 沒有 Infinity；`decimal.MaxValue` 一按上下鍵就溢位 |
| Script 的 `Min`/`Max` 型別 | `double?` | Int 與 Double 共用 |
| Rendering 觸發 | 沒有按鈕，由 Analysis 結尾與 Update 觸發，不切分頁 | Analysis 的重點是檢視 Config |
| 屬性表形式 | `[Label] [編輯控制項]` 逐列排列 | Tab 直接跳到下一個欄位 |
| 屬性表的編輯控制項 | Int／Double／Text → TextBox；Enum → ComboBox；Bool → CheckBox | 依值的型別給最直覺的輸入方式 |
| 屬性表寫回時機 | 每個控制項一改就寫回 model | btnUpdate 立即反映 |
| 屬性表驗證 | 即時驗，不合法轉 `LightPink` + tooltip；切換 Key 時也驗 | 錯誤一眼看得到 |
| 驗證失敗時 | 只標紅，不擋輸入、不擋離開 | 欄位彼此牽連，擋住游標會把人鎖死在修不好的欄位裡 |
| 錯誤寫 Log 的時機 | 離開欄位時仍不合法才寫；Rendering／Update 擋下時逐一列出 | 逐字輸入的中間狀態不洗版 |
| Enum 尚無 Options 時的 Content | 文字框，保留原值 | 空下拉選不到東西，等於死路 |
| 重驗範圍 | 任一欄改動後重驗整組 | 欄位互相影響，只驗一欄紅底會過期 |
| Description 編輯框 | 多行，高度為單行的 3 倍 | 說明常有多行 |
| Section 註解 | 可編輯，隨 Update 寫回 | 與 Key 的屬性一樣能在工具內維護 |
| 按鈕啟用依據 | 內容與基準比較 | 改回原值即停用 |
| btnUpdate 的比較對象 | `IniWriter.Write(_model)` + Namespace + BaseName | 不影響產出的欄位不會讓按鈕亮；Namespace／BaseName 只能經由 Update 生效 |
| Analysis 後的 btnUpdate | 直接可用，直到第一次 Update；不算進 `HasPendingChanges` | 不改任何欄位也能把 ini 整理成標準格式；重新 Analysis 不誤跳警告 |
| 紅底與 btnUpdate | 照樣可用，按下才擋 | 按下去會在 Log 說明為什麼被擋 |
| 有未 Update 的修改時按 Analysis | 先跳 YesNo 確認 | 避免誤丟修改 |
| Analysis 失敗時的 Script | 清掉（Preview／Copy／Export 一起失效） | 不對著上一份 ini 的內容動作 |
| 只 Load Script 時的 tabAnalysisResult | 有 model **或** Script 就啟用 | Load 後仍能 Preview／Copy／Export |
| Load／Save Script | 主選單 `File` | 檔案操作集中在選單 |
| Script 顯示位置 | Config 分頁內的子分頁（Editor／Script） | 與產生它的屬性編輯畫面相鄰 |
| Export 按鈕位置 | Preview 分頁工具列右側 | 與它輸出的 GroupBox 放在一起 |
| Export 前確認 | `MessageBox` 列出四檔、各檔內容、Namespace、欄位數 | 選目錄前就知道會寫出什麼 |
| 選輸出目錄 | Vista 風格 `FolderSelectDialog` | 可直接貼路徑 |
| Copy 的序列化 | 開離線 `DesignSurface` 當主機 | 沒有主機時屬性不會被序列化 |
| Copy 的控制項來源 | `GroupBoxRenderer` 畫範本再抄屬性 | Preview 與 Copy 保證一致，不維護第二套建構邏輯 |
| Copy 抄哪些屬性 | 有序白名單 | 不會搬走 `Font` 這類不該跟著跑的屬性 |
| 已複製提示 | 獨立的 `tipCopied` 氣泡 | 不影響 Label 的 tooltip |
| 控制項命名 | 一律取有意義的名字，欄位名與 `Name` 字串一致 | 版面靠名字讀 |
| 發佈形式 | Costura 內嵌成單一 exe | 只需複製一個檔案 |

## CLI（IniUiGenerator.Cli）

### 產碼模式

| 形式 | 說明 |
| --- | --- |
| `-i <ini> -o <資料夾>` | 完整寫法 |
| `<ini> -o <資料夾>` | ini 用位置參數 |
| `<ini> <資料夾>` | 兩個位置參數：第一個是 ini，第二個是輸出資料夾 |
| `-i <ini>` | 輸出到 ini 所在的資料夾 |
| `<ini>` | 同上 |

`-f <字型[:大小]>` 同時用於量測版面與寫入產出的 Designer：`UserControl` 會輸出 `Font`，`AutoScaleDimensions` 改為該字型量得的值。字型未安裝或格式錯誤時以結束碼 2 中止，不寫任何檔案。沒有 `-f` 時不輸出 `Font`，維持 `6F, 12F`。

### 整理 ini 結構（`-r, --reformat`）

把 ini 的註解整理成結構化格式（`Name`／`Description`／`Type`／`Option`／`Min`／`Max`…）。輸入形式與產碼模式相同，但輸出是 ini 檔：

| 形式 | 輸出 |
| --- | --- |
| `-r -i <ini> -o <輸出ini>`、`-r <ini> -o <輸出ini>`、`-r <ini> <輸出ini>` | 指定的檔案 |
| `-r -i <ini>`、`-r <ini>` | `<檔名>_output.ini`（同資料夾） |
| `-r <ini> --in-place` | 直接覆蓋輸入檔 |

- 輸出路徑與輸入相同時必須明確加 `--in-place`；`--in-place` 不能與輸出路徑並用。
- 產碼專用旗標（`-n -s -f --flat --emit-script --no-ns-folder --continue-on-error`）在此模式下報錯。`--dry-run`、`--no-overwrite`、`-v` 可用。
- 為避免毀損資料，輸入不是合法 UTF-8（無 BOM）、或有內容無法保留（Section 外的 key、無效行、重複 key）時拒絕寫檔。
