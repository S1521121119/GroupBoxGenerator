# GroupBoxGenerator 規格書

> 本檔為定案規格。實作步驟與驗證方式見 [implementation-plan.md](implementation-plan.md)。
> 新開對話時，請先讀這兩份檔案再動工。
>
> 定案日期：2026-08-21
> 修訂：2026-08-21 — 於 Rendering 與 Generator 之間插入 **Script 中間層**（第 4 節）。
> 修訂：2026-08-24 — 加入 **ini 註解結構**與 ToPlain 反寫（第 1、9 節）、**Double 型別**（第 2 節）、Type 切換改為顯示／隱藏（第 3 節）、Analysis 自動 Rendering（第 1 節）、**Copy 到設計工具**（第 10 節）。
> 修訂：2026-08-28 — 輸入控制項 **Anchor**、產出的 GroupBox `Dock = Fill`（第 5、6、10 節）；選資料夾改用 Vista 風格的 `FolderSelectDialog`（第 6 節）。
> 修訂：2026-11-09 — **UI 重排**：拿掉 Rendering 按鈕（只由 Analysis 自動觸發）、Generator 改名 **Export** 並移到 Preview 分頁、**Export 前先跳確認視窗**列出輸出內容、Load／Save Script 移到 **File 選單**、Script 分頁併入 Config 分頁（第 1、4.3、5、6、7、8 節）；**Type 切換立即生效**（第 3 節）；以 Costura 打包成**單一 exe**（第 0 節）。
> 修訂：2026-11-09（二）— ToPlain 改為 **Update**：反寫回 `txtTextContent` 並重跑 Rendering，拿掉 `Plain` 分頁（第 9 節）；
> btnAnalysis／btnUpdate／tbAnalysisResult **依內容有沒有改變決定啟用**（第 11 節）；四個 VS 預設名改名（第 8 節）。

---

## 0. 目標環境

.NET Framework 4.8 / WinForms / C# 7.3。

ini 解析用 `ini-parser 2.5.2`（已還原於 `packages\ini-parser.2.5.2\lib\net20\INIFileParser.dll`，csproj 已參考）。

Script 序列化用 `Newtonsoft.Json 13.0.3`（net45 lib，適用 net48）。

Copy 到設計工具需參考 `System.Design`（`DesignSurface` 與 `CodeDomComponentSerializationService` 都在裡面）。

發佈形式為**單一 exe**：`Costura.Fody 6.2.0`（搭配 `Fody 6.9.3`，`FodyWeavers.xml` 只開 `<Costura />`）在建置時把
`INIFileParser.dll`、`Newtonsoft.Json.dll` 內嵌進 `GroupBoxGenerator.exe`。csproj 另設
`AllowedReferenceRelatedFileExtensions = .pdb`，參考組件的 XML 文件檔不再複製到輸出目錄。

已驗證可用 API：

- `IniParser.Parser.IniDataParser`：`Parse(string)` → `IniData`（不需寫暫存檔）、`Configuration`、`HasError`、`Errors`
- `IniParser.Model.SectionData`：`SectionName`、`Comments`、`TrailingComments`、`Keys`
- `IniParser.Model.KeyData`：`KeyName`、`Value`、`Comments`
- `IniParser.Model.Configuration.IniParserConfiguration`：`CommentString`、`CommentRegex`、`ThrowExceptionsOnError`、`SkipInvalidLines`、`CaseInsensitive`

## 管線總覽

```
ini text (txtTextContent) ──Analysis──▶ Config 分頁 (dgv) ──Rendering（自動）──▶ Script (JSON) ──┬──Export──▶ 三個 .cs
          ▲                                     │                                               ├──Copy────▶ 剪貼簿（貼進 VS 設計工具）
          └──────────── Update（反寫）─────────┘                         File ▸ Load ──┘└──────────▶ Preview 分頁
```

- **Analysis**：ini 文字 → Config 分頁（Section／Key 清單／屬性表），接著**自動跑一次 Rendering**。
- **Update**：Config 分頁當下內容 → 重跑 Rendering → 成功後反寫成 ini 文字（帶結構化註解）放回 `txtTextContent`。Analysis 的反向（舊稱 ToPlain）。
- **Rendering**：Config 分頁當下內容 → **Script**，再由 Script 畫出 Preview。**沒有獨立按鈕**，由 Analysis 與 Update 觸發。
- **Export**：**只讀 Script** → 三個 .cs 檔（舊稱 Generator）。
- **Copy**：**只讀 Script** → 剪貼簿，可直接貼進 Visual Studio 的 WinForms 設計工具畫面。

Analysis 與 Update 兩顆按鈕**只在「按下去會得到不同結果」時才可用**，規則見第 11 節。

Script 是**自足**的：所有識別字、座標、尺寸、enum 成員名在產生 Script 時就已推導完畢並寫死在裡面。因此手上只要有一份 Script 檔就能產碼，不需要原始 ini、不需要 Config 分頁狀態。使用者可以存檔、用任意文字編輯器手改、再載回來產碼。

## 輸入

`txtTextContent` 放入 ini 的 Section（目前先只支援一個 Section）。例如：

```ini
[General]
lastMacAddress=C0:18:50:91:34:73
recentVersion=1.0.0.911
type=mock
hostCallLogLevel=0
```

---

## 1. Analysis（btnAnalysis）

1. 清空 `txtSectionName` / `txtSectionComment` / `lstKeyList` / `dgvValueProperty`。
2. `IniDataParser.Parse(txtTextContent.Text)` 解析（`ThrowExceptionsOnError = false`、`SkipInvalidLines = true`，解析錯誤逐條寫 Log）。
3. **只取第一個 Section**；其餘逐條 `WARN ignored section: {name}`，不擋流程。
4. `txtSectionName` ← SectionName；`txtSectionComment` ← Section 註解（`Comments`，去掉 `;` 前綴，唯讀）。
5. `lstKeyList` ← Key 清單。選取項目 → 刷新 `dgvValueProperty`。
6. 完成後**自動跑一次 Rendering**（`RunRendering(false)`），但**留在 Config 分頁**不切走。

> Analysis 的重點仍是讓人檢視 Config，所以刻意不跳去 Preview；要看畫面就自己切到 Preview 分頁。

解析不出任何 Section 時（`IniAnalyzer.Parse` 回傳 `null`），`txtTextContent` 底色轉 `LightPink` 並 Log `Analysis aborted`；
下一次按 Analysis 會先把底色還原成 `Window`。

失敗時**一併清掉 Script**（`txtScript` 清空、Preview 清空、Save Script 置灰）。舊 Script 屬於上一份 ini，
留著會讓 Preview／Copy／Export 對著已經不存在的內容動作。結果 `_model` 與 `_script` 都是 `null`，`tbAnalysisResult` 隨之停用。

**Config 分頁有尚未 Update 的修改時**（第 11 節的 `HasPendingChanges`），按 Analysis 會先跳 `MessageBox`（YesNo、警告圖示）：
「Config 分頁有尚未 Update 的修改，重新 Analysis 會放棄這些修改。要繼續嗎？」選「否」→ Log `Analysis cancelled (pending changes kept)`，什麼都不動。

### 註解的兩條解析路徑

Key 註解先試**結構化格式**（見下一節）；認不出來才走原本那條路——整段註解當說明、`{a|b|c}` regex 抓候選、其餘靠值推斷。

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
; Option:{FCT|RUNIN|AFT}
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

無界慣例值：`Int` 是 `int.MinValue` / `int.MaxValue`，`Double` 是 `-Inf` / `Inf`。

**解析規則**

- 判定為結構化的條件：去掉 `;` 後的**第一行非空行**是 `Name:`。不符就整段走舊路徑。
- 標頭 = 六個關鍵字之一接冒號（忽略大小寫）；其餘行都算上一個標頭的續行。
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
> 反過來要把 `3` 當成 Double，在 dgv 手動改 Type 即可。

### Double 的細節

- **小數位數**由值的字面值推：`3.14` → 2 位，沒有小數點 → 1 位（給 0 位等於退化成整數框），上限 6 位。
  算出來寫進 Script 的 `DecimalPlaces`，同時決定 NumericUpDown 的 `Increment`（2 位 → `0.01`）。
- 控制項仍是 `NumericUpDown`，但它的 `Value` 是 `decimal`，所以產出的碼要顯式轉換：
  `nudX.Value = (decimal)value` 與 `(double)nudX.Value`。
- **無界不能寫 `±Infinity`**：`decimal` 沒有無限大，JSON 也沒有 Infinity 字面值。
  Script 裡寫 `null`，Preview 與 Designer 各自退回一個安全的極值（`1e15`，而不是 `decimal.MaxValue`
  ——後者一按上下鍵就會溢位）。

> **`0` / `1` 不算 Bool**：推斷順序是 Bool 先於 Int，若把 `0`/`1` 列進 Bool 候選，
> 像 `hostCallLogLevel=0` 這種等級值就永遠推不出 Int，第 3 節的 Min/Max 兩列也就沒有用武之地。
> 代價是 `enableTrace=0` 會被推成 Int，需要在 dgv 手動改 Type——這條路是通的，反過來則不通。

### Enum 候選值來源（兩條路都保留）

- regex 掃 Key 註解抓 `{...|...|...}`，忽略大括號內外的空白與其他文字。
  `; 連線型態 { mock | real |sim } 預設 mock` → 候選 `mock`/`real`/`sim`，Comment 顯示 `連線型態 預設 mock`。
- 抓到的候選填進 dgv `Options` 列作為預設，使用者可手動增刪改。

**Rendering 以 dgv 當下內容為準**，不回頭讀 ini。改 ini 後重按 Analysis 等同重載預設值。

---

## 3. dgvValueProperty：屬性表（2 欄 `Property` / `Value`）

列順序與 ini 註解結構的區塊順序一致：

| Property | 可編輯 | 說明 |
|---|---|---|
| KeyName | 唯讀 | ini 原始 key |
| Name | 文字 | Label 顯示名，對應 `; Name:`。預設為 KeyName 拆詞的結果 |
| Type | ComboBox cell | Text / Int / Double / Bool / Enum |
| Options | 逗號候選清單 | 非 Enum 時**隱藏** |
| Min | 文字 | 非數值型別時**隱藏**。可填 `-Inf` |
| Max | 文字 | 非數值型別時**隱藏**。可填 `Inf` |
| Content | 依 Type | Enum **且 Options 非空**→ComboBox cell／Bool→ComboBox cell（True/False）／其餘→文字 |
| Description | 文字 | 對應 `; Description:`，可多行 |

**用不到的列直接隱藏，不置灰**——置灰只是說「不能改」，隱藏才說得清「這個型別根本沒有這個概念」。

適用性判斷集中在 `KindRules` 一處，與第 9 節 Update 反寫的區塊取捨、以及範圍驗證共用同一套規則：

| 欄位 | Text | Int | Double | Bool | Enum |
|---|---|---|---|---|---|
| Options | – | – | – | – | ✓ |
| Min / Max | – | ✓ | ✓ | – | – |

切換 Type 時 `Min`/`Max` 會**重設為新型別的無界慣例值**（Int → int 極值、Double → `±Inf`）；
舊型別留下來的邊界對新型別沒有意義，留著只會誤導。

### Type 切換立即生效

Type 下拉**一選就生效**，不必等游標離開那一格。生效時依序做：

1. 寫回 `KeyModel.Kind`，`Min`/`Max` 重設為新型別的無界慣例值（同步更新那兩格的文字）。
2. 重建 Content 那一格（文字框／下拉，規則見上表）。改成 Bool 時，Content 同步成下拉顯示的 `True`/`False`——
   畫面與 model 不能各說各話。
3. 依新型別顯示／隱藏 Options、Min、Max 三列。
4. 重驗整組可見的列。

完成後游標回到原本那一格（Type 那一列永遠可見，所以就是停在 Type 上）。

實作上有兩個關鍵：

- **下拉一選就提交**：`CurrentCellDirtyStateChanged` 遇到下拉 cell 就 `CommitEdit`，提交後由 `CellValueChanged` 接手。
  DataGridView 預設要離開 cell 才提交，選完新型別畫面毫無反應，看起來就像表格沒跟著改。
- **重建延到事件結束之後**（`BeginInvoke`）：換掉 cell 物件、隱藏列都不能碰到目前 cell，得先把游標挪開；
  但在 `CellEndEdit`／`CellValueChanged` 裡改 `CurrentCell` 是 `SetCurrentCellAddressCore` 的重入呼叫，會擲例外。

> 這一條也是踩過才知道的。舊版在 `CellEndEdit` 裡直接挪游標，再用 `catch` 把例外吞掉，
> 結果列的顯示／隱藏整段沒有生效：Type 改成 Enum 了，畫面上卻還是 Min/Max、沒有 Options。
> Options 編輯完之後重建 Content 那一格也走同一條延後的路徑。

範例（Type = Enum 時，Min/Max 兩列不存在於畫面上）：

```
| Property    | Value          |
|-------------|----------------|
| KeyName     | type    (唯讀) |
| Name        | Type           |
| Type        | Enum      (v)  |
| Options     | mock,real,sim  |
| Content     | mock      (v)  |
| Description | 連線型態 預設 mock |
```

### 驗證

**`CellValidating` 即時驗**，不合法的 cell 轉紅底 + 設 `ErrorText`（hover 可看訊息），同時 Log 一筆。Update 時若仍有紅格則擋下。

**但不設 `e.Cancel`**——只標紅，不擋人離開那一格。

> 這一條是踩過才知道的。擋下離開編輯看似嚴謹，實際上會把人鎖死在格子裡：
> 這些欄位彼此牽連，有些格子的問題根本不在它自己身上。
> 把 Type 從 Text 改成 Enum 的當下，Content 必然驗不過（還沒有任何候選值），
> 而要修好它得先去填 Options——偏偏 `Cancel` 讓游標離不開 Content，就再也動不了。
> 真正的關卡放在 Update 的「還有紅格就擋下」，以及產碼前的 Script 驗證。

同理，**Type 改成 Enum 而 Options 還空著時，Content 給的是文字框而不是空下拉**。
空下拉選不到東西、又會把原本的值清掉，等於是條死路；文字框至少留著原值，
等 Options 填好再自動換成下拉，原值若在候選清單裡就直接接回去。

欄位之間會互相影響，所以**改完 Type／Options／Min／Max 都要重驗整組可見的列**，
不能只驗剛編輯完的那一格，否則紅底會停在過期的狀態（例如 Options 填好了，Content 卻還紅著）。

驗證項目：

- Type=Enum 但 Options 空
- Min > Max
- Min/Max 非合法數值（`-Inf` / `Inf` 算合法）
- Type=Enum 時 Content 不在 Options 清單中
- Content 無法轉成 Type 對應型別，或落在 Min/Max 之外

隱藏的列**不列入**檢查——看不見的紅格擋住 Rendering 只會讓人一頭霧水。

> Export 不看 dgv，因此這組驗證只在 Rendering 這一關把守；Script 自己另有一組驗證，見第 4.4 節。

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
  "SchemaVersion": 3,
  "Namespace": "CustomSetting",
  "BaseName": "General",
  "SectionName": "General",
  "SectionComment": "",
  "ControlClassName": "GeneralSettingControl",
  "PresenterClassName": "GeneralPresenter",
  "SettingClassName": "GeneralSetting",
  "Layout": {
    "Pad": 10,
    "LabelGap": 10,
    "CtrlWidth": 160,
    "LabelHeight": 26,
    "RowMargin": 6,
    "TopMargin": 3,
    "ContentTop": 15,
    "LabelWidth": 107,
    "GroupBoxName": "gbxGeneral",
    "GroupBoxText": "General",
    "GroupBoxWidth": 297,
    "GroupBoxHeight": 162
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
      "LabelBounds": { "X": 10, "Y": 16, "Width": 107, "Height": 26 },
      "ControlBounds": { "X": 127, "Y": 18, "Width": 160, "Height": 22 }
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
      "EnumTypeName": "GeneralType",
      "Options": [
        { "Value": "mock", "Member": "Mock" },
        { "Value": "real", "Member": "Real" },
        { "Value": "sim",  "Member": "Sim"  }
      ],
      "LabelBounds": { "X": 10, "Y": 71, "Width": 107, "Height": 26 },
      "ControlBounds": { "X": 127, "Y": 74, "Width": 160, "Height": 20 }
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
      "LabelBounds": { "X": 10, "Y": 100, "Width": 107, "Height": 26 },
      "ControlBounds": { "X": 127, "Y": 102, "Width": 160, "Height": 22 }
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
      "LabelBounds": { "X": 10, "Y": 129, "Width": 107, "Height": 26 },
      "ControlBounds": { "X": 127, "Y": 131, "Width": 160, "Height": 22 }
    }
  ]
}
```

欄位語意：

| 欄位 | 說明 |
|---|---|
| `SchemaVersion` | 目前固定 `3`。載入時不符即擋下並 Log ERROR |
| `Namespace` / `BaseName` | 來自 Config 分頁 |
| `SectionName` / `SectionComment` | 只用於 GroupBox 文字與產碼註解 |
| `ControlClassName` / `PresenterClassName` / `SettingClassName` | 已推導完的類別名。**改這裡就等於改產出的類別名**，Export 不會從 `BaseName` 重推 |
| `Layout.*` | 已算好的排版常數與尺寸，Preview 與 Designer 共用同一組數字。`ContentTop` 是標題帶佔掉的高度（跟著字型走） |
| `Fields[].Kind` | `Text` / `Int` / `Double` / `Bool` / `Enum` |
| `Fields[].PropertyName` | POCO 屬性名，也用來組 `Update{PropertyName}Value` / `Get{PropertyName}Value` |
| `Fields[].LabelName` / `ControlName` | Designer 產出的欄位名 |
| `Fields[].Options` | 僅 Enum 用。`Value` = ini 原字（給 Preview 下拉與 `Enum.Parse`），`Member` = 產出的 enum 成員名 |
| `Fields[].Content` | 一律存成字串，語意依 `Kind` 解讀。Enum 存 `Value`（非 `Member`） |
| `Fields[].Min` / `Max` | 僅 Int / Double 用，其餘為 `null`。Double 的無界側也寫 `null`（JSON 沒有 Infinity 字面值） |
| `Fields[].DecimalPlaces` | 僅 Double 用，其餘為 `0`。同時決定 NumericUpDown 的 `Increment` |
| `Fields[].Description` | 說明文字，來自註解結構的 `Description` 區塊，用於 tooltip 第二行與 POCO 屬性的 XML 註解 |
| `Fields[].*Bounds` | 絕對座標（相對 GroupBox 內部），Preview 與 Designer 都直接吃這組數字。`ControlBounds.Height` 是該控制項的**自然高度**，不是固定列高 |

不適用的欄位一律寫 `null`（不省略），讓手改的人一眼看得出有哪些格子可填。

> Script **不帶**候選值的逐項說明（`; Option:` 底下那些 `x: 說明`）。那是給人看的文件，
> 產碼用不到，留在 `KeyModel` 由 Update 原樣寫回即可。

### 4.3 UI（Config 分頁內的 Script 子分頁＋File 選單）

Script 不再是 `tbAnalysisResult` 的第三個分頁，而是 **Config 分頁裡的子分頁**，與屬性編輯畫面並列：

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

Load／Save 移到主選單 **File**：`File ▸ Load Script`（`tsmiLoadScript`）、`File ▸ Save Script`（`tsmiSaveScript`）。

- `txtScript` **唯讀**。要手動調整就 Save Script → 用外部編輯器改 → Load Script。
- **Load Script**：`OpenFileDialog` → 反序列化 → 跑 4.4 驗證 → 通過才成為當下 Script，填入 `txtScript`、依它重畫 Preview、Log 一筆。失敗則保留原本的 Script，Log ERROR。
- **Save Script**：`SaveFileDialog`（預設檔名 `{BaseName}.gbscript.json`）→ 把當下 Script 寫檔。尚無 Script 時選單項目置灰。
- 載入的 Script **不回寫 Config 分頁**。兩邊不同步是預期行為，不警告。

### 4.4 Script 驗證

Rendering 產出 Script 後、載入時、Export 前各跑一次，任一條不過就擋下並逐條 Log ERROR：

- `SchemaVersion` 不等於 3
- `Namespace` / `BaseName` / `ControlClassName` / `PresenterClassName` / `SettingClassName` 空白或非合法 C# 識別字
- `Fields` 為空
- 任一 `Field` 的 `PropertyName` / `LabelName` / `ControlName` 空白或非合法識別字
- `LabelName` / `ControlName` / `PropertyName` 在整份 Script 內重複
- `Kind` 不是 `Text` / `Int` / `Double` / `Bool` / `Enum` 五種之一
- `Kind=Enum` 但 `Options` 空、或 `EnumTypeName` 非合法識別字、或任一 `Member` 非合法識別字、或 `Member` 重複、或 `Content` 不在 `Options` 的 `Value` 之中
- `Kind=Int` 但 `Min > Max`、或 `Content` 非合法 int、或 `Content` 不在 `[Min, Max]` 內
- `Kind=Double` 但 `Min > Max`、或 `Content` 非合法數值、或 `Content` 不在 `[Min, Max]` 內、或 `DecimalPlaces` 不在 `[0, 15]`
- `Kind=Bool` 但 `Content` 無法轉成 bool

`Min` / `Max` 為 `null` 代表該側無界，不算錯。

> 這組驗證假設 Script 可能是人手改過的，因此比 dgv 那組更嚴（多了識別字合法性與重名檢查）。

---

## 5. Rendering（由 Analysis／Update 觸發）

沒有獨立按鈕，由 Analysis 尾端與 Update 呼叫 `RunRendering(false)`。回傳值表示有沒有產出新的 Script——Update 靠它決定要不要反寫與重設比較基準。

**流程**：驗證 dgv → 檢查 `BaseName` 是合法識別字 → 產生 Script → 跑 4.4 驗證 → 填入 `txtScript` → 依 Script 重畫 Preview。
**不切分頁**（`RunRendering` 的 `switchTab` 參數目前恆為 `false`）。

- 尚未 Analysis、dgv 有紅格、`BaseName` 非法、Script 驗證不過，都擋下並 Log ERROR，不動 Script 也不動 Preview。
- `pnlPreview.Controls.Clear()` 後重畫，重跑不疊圖。
- **Preview 一律從 Script 畫**，不直接讀 dgv。這等於順便驗證了 Script 的自足性：Preview 畫得出來，代表 Script 裡的資訊足夠。
- 建立**可互動的真控制項**（可打字、可下拉、可 hover 看 tooltip）。改動不回寫 dgv、也不回寫 Script。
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
Pad = 10; LabelGap = 10; CtrlWidth = 160; LabelHeight = 26
RowMargin = 6; TopMargin = 3; LabelSlack = 8

LabelWidth   = max(MeasureText(每個 LabelText)) + LabelSlack
ContentTop   = GroupBox.DisplayRectangle.Top          ← 量出來的，預設字型下為 15
CtrlLeft     = Pad + LabelWidth + LabelGap
CtrlHeight[i]= 該控制項在該字型下的自然高度            ← 量出來的，見下表

第 0 列 Ctrl.Y = ContentTop + TopMargin
第 i 列 Ctrl.Y = 第(i-1)列 Ctrl.Y + CtrlHeight[i-1] + RowMargin
第 i 列 Ctrl   = (CtrlLeft, Ctrl.Y, CtrlWidth, CtrlHeight[i])
第 i 列 Label  = (Pad, Ctrl.Y + CtrlHeight[i]/2 - LabelHeight/2, LabelWidth, LabelHeight)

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
先前版本統一寫 26 從來沒有生效過，導致腳本裡的數字與畫面實況對不上。
因此列距也不是定值：`RowMargin` 只是列與列之間的空隙，實際間距等於上一列控制項的高度加它。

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

## 6. Export（btnExport，舊稱 Generator）

按鈕在 **Preview 分頁工具列的右側**（左側是 Copy）。兩顆都是對「下方看到的那個 GroupBox」動作，擺在一起。

**流程**：取當下 Script → 跑 4.4 驗證 → **確認視窗列出將輸出的內容** → `FolderSelectDialog` 選目錄 →
若有同名檔則 `MessageBox` 列出並問是否覆寫 → 寫三個檔（UTF-8 含 BOM）→ Log。

- 尚無 Script（沒 Analysis 過、也沒 Load 過）→ 擋下並 Log `ERROR no script; press Analysis or load a script first`。
- Script 驗證不過 → 逐條 Log ERROR，再 Log `Export aborted`。
- 確認視窗按「取消」、選目錄取消 → Log `Export cancelled`；拒絕覆寫 → Log `Export cancelled (overwrite declined)`。
- **不讀 dgv、不讀 ini、不看 Preview**。
- 選目錄用 `FolderSelectDialog`（Vista 風格的 `IFileOpenDialog` + `FOS_PICKFOLDERS`），可以直接貼路徑；
  舊的 `FolderBrowserDialog` 只有樹狀清單。

### 輸出確認視窗

`MessageBox`（`OKCancel`、Information 圖示，標題 `Export`），在選目錄**之前**跳出，內容全部取自 Script：

```
將依目前的 Script 輸出以下 3 個檔案：

• GeneralSettingControl.cs
    UserControl GeneralSettingControl（Update/Get 方法）
• GeneralSettingControl.Designer.cs
    版面配置（InitializeComponent）
• GeneralPresenter.cs
    enum GeneralType、GeneralSetting（POCO）、GeneralPresenter

Namespace：CustomSetting
欄位數：5

按「確定」後選擇輸出資料夾。
```

- Presenter 那一行的 `enum ...` 只在有 Enum 欄位時出現，多個 enum 以逗號分隔。
- 檔名與類別名一律走 `CodeGenerator.*FileName` 與 Script 欄位，與實際寫出的檔案保證一致。

### 產出三檔

檔名與類別名一律取自 Script（`ControlClassName` 等），不從 `BaseName` 重推：

```
{ControlClassName}.cs           class {ControlClassName} : UserControl（Update/Get 方法 + Presenter 建立）
{ControlClassName}.Designer.cs  InitializeComponent()（版面；內部 GroupBox 欄位取 Layout.GroupBoxName）
{PresenterClassName}.cs         enum {EnumTypeName} / class {SettingClassName} (POCO) / class {PresenterClassName}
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
| UserControl | `{Base}SettingControl` | `GeneralSettingControl` | `ControlClassName` |
| POCO | `{Base}Setting` | `GeneralSetting` | `SettingClassName` |
| Presenter | `{Base}Presenter` | `GeneralPresenter` | `PresenterClassName` |
| enum | `{Base}{Key}` | `GeneralType` | `Fields[].EnumTypeName` |

### 識別字命名規則（與既有 `MainForm` 一致）

- 控制項欄位：型別前綴 + PascalCase → `lblLastMacAddress` / `txtLastMacAddress` / `nudHostCallLogLevel` / `cmbType` / `chkEnableTrace` / `gbxGeneral`
- 私有資料欄位：`_camelCase` → `_setting`、`_view`、`_presenter`
- 公開成員：PascalCase
- ini key 含非法識別字字元時清成合法識別字，Log 記一筆

以上都在**產 Script 時**完成；Script 之後這些名字就是字面值，手改 Script 即可覆寫。

### enum 規則

`Fields[].Options[].Member` 預設 PascalCase（`Mock`/`Real`/`Sim`）；ini → enum 用 `Enum.Parse(type, s, ignoreCase: true)`。

> **已知取捨**：反向 `ToString()` 會把 `mock` 寫成 `Mock`。目前沒有寫回 ini 的路徑所以不影響；日後要加 SaveToIni 再處理。

### 執行緒安全

所有對 UI 元件的讀寫都走 `InvokeRequired` / `Invoke` 遞迴自呼叫的固定結構，**逐 Field 一組方法**，且**一律用 `Action` + 局部變數捱回**（不用 `Func`）。方法住在 UserControl（控制項維持 `private`，**不改 `internal`**）：

```csharp
// GeneralSettingControl.cs
public void UpdateTypeValue(GeneralType value)
{
    if (cmbType.InvokeRequired)
    {
        cmbType.Invoke(new Action(() => UpdateTypeValue(value)));
    }
    else
    {
        cmbType.SelectedItem = value;
    }
}

public GeneralType GetTypeValue()
{
    var result = default(GeneralType);
    if (cmbType.InvokeRequired)
    {
        cmbType.Invoke(new Action(() => result = GetTypeValue()));
    }
    else
    {
        result = (GeneralType)cmbType.SelectedItem;
    }
    return result;
}
```

方法名為 `Update{PropertyName}Value` / `Get{PropertyName}Value`，控制項名取 `ControlName`。

### UserControl 對外介面

**不產強型別 property**，只有上述 Update/Get 方法，外加公開 Presenter：

```csharp
private readonly GeneralPresenter _presenter;
public GeneralPresenter Presenter => _presenter;

public GeneralSettingControl()
{
    InitializeComponent();
    _presenter = new GeneralPresenter(this);
}
```

宿主用法：

```csharp
ctrl.UpdateTypeValue(GeneralType.Real);   // 單一 Key
ctrl.Presenter.Pull();                    // 整組
var s = ctrl.Presenter.Setting;
```

### Presenter 內容

持有 `_view` 與 `_setting`，公開 `Setting`，並產生 Pull（View → Setting）/ Push（Setting → View），內部只是把 Update/Get 方法串起來。

```csharp
public class GeneralPresenter
{
    private readonly GeneralSettingControl _view;
    private GeneralSetting _setting = new GeneralSetting();

    public GeneralSetting Setting
    {
        get => _setting;
        set => _setting = value;
    }

    public GeneralPresenter(GeneralSettingControl view)
    {
        _view = view;
    }

    public void Pull()   // View → Setting
    {
        _setting.LastMacAddress = _view.GetLastMacAddressValue();
        _setting.Type = _view.GetTypeValue();
        // ...
    }

    public void Push()   // Setting → View
    {
        _view.UpdateLastMacAddressValue(_setting.LastMacAddress);
        _view.UpdateTypeValue(_setting.Type);
        // ...
    }
}
```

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
[2026-08-21 14:04:35.902]	Wrote D:\out\GeneralSettingControl.cs
[2026-08-21 14:04:35.904]	Wrote D:\out\GeneralSettingControl.Designer.cs
[2026-08-21 14:04:35.906]	Wrote D:\out\GeneralPresenter.cs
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
│                          ││ │ │ Comment   [              ] (唯讀)  │
│                          ││ │ │ Keys        | Property | Value     │
│                          ││ │ │ [lstKeyList]| [dgvValueProperty]   │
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

- `tbAnalysisResult` 分頁順序：`tpConfig` / `tpPreview`。
- `tpConfig` 內的子分頁順序：`tpEditor`（屬性編輯）/ `tpScript`（唯讀 JSON）。
- 主選單：`File`（Load Script / Save Script）、`View`（版面方向與子面板模式）。

### 控制項命名

**不留 `tabPage1` / `splitContainer1` 這類預設名。** 版面靠名字讀，預設名等於沒有名字。

前綴沿用專案既有慣例：

| 前綴 | 型別 | 前綴 | 型別 |
|---|---|---|---|
| `tlp` | TableLayoutPanel | `tp` | TabPage |
| `pnl` | Panel／FlowLayoutPanel | `spl` | SplitContainer |
| `tb` | TabControl | `tss` | ToolStripSeparator |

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
   │     │  ├─ pnlSourceTools ─ btnAnalysis
   │     │  └─ txtTextContent                ini 原文，可編輯；Update 反寫回這裡
   │     └─ tbAnalysisResult                 有 model 或 Script 才啟用（第 11 節）
   │        ├─ tpConfig ─ tlpConfigPage                              第 0 列子分頁，第 1 列工具列（35px）
   │        │             ├─ tbConfigView
   │        │             │  ├─ tpEditor ─ tlpConfigBody ─ (Section/Namespace/BaseName/Comment)
   │        │             │  │                           └─ tlpKeyProperty ─ lstKeyList / dgvValueProperty
   │        │             │  └─ tpScript ─ txtScript
   │        │             └─ pnlConfigTools ─ btnUpdate              （靠右）
   │        └─ tpPreview ─ tlpPreviewBody                            第 0 列兩欄工具列，第 1 列跨欄
   │                      ├─ pnlPreviewTools ─ btnCopy              （左）
   │                      ├─ pnlExportTools ─ btnExport              （右）
   │                      └─ pnlPreview      ← GroupBox 畫在這裡
   └─ pnlInformation ─ rtxLogBox
```

分頁內部的版面容器叫 `tlpConfigBody` / `tlpPreviewBody` 而不是 `tlpConfig` / `tlpPreview`——
後者與分頁本身的 `tpConfig` / `tpPreview` 只差一個字母，讀起來太容易看錯。

`Preview` 分頁自己帶一條工具列，`btnCopy`（左）與 `btnExport`（右）都放在那裡：它們處理的就是下方
`pnlPreview` 裡看到的那個 GroupBox，擺在一起比擺在共用動作列上直觀。`btnUpdate` 則放在 Config 分頁底部，
它套用的是上方屬性表的內容。

`tpConfig` 的外層容器叫 `tlpConfigPage`、子分頁的 TabControl 叫 `tbConfigView`，同樣是為了不跟 `tpConfig` / `tlpConfigBody` 混淆。

功能表的兩條分隔線依「它隔開了什麼」命名：`tssOrientation`（其後是版面方向）、
`tssSubPanelMode`（其後是子面板模式）。

> 欄位名與 `Name` 屬性字串必須一致。兩者對不起來時，設計工具顯示的是 `Name`、
> 程式碼用的是欄位名，追起版面來會一直對不上。

---

## 9. Update（btnUpdate，Config 分頁底部；舊稱 ToPlain）

**流程**：重跑 Rendering（`RunRendering(false)`）→ 成功才把 Config 分頁當下內容反寫成 ini 文字、放回 `txtTextContent`
→ 以此重設比較基準（第 11 節）→ Log `Update done: {n} keys`。

- 尚未按過 Analysis（`_model` 為 `null`）→ 擋下並 Log ERROR。
- dgv 還有紅格 → 擋下並 Log ERROR，不寫任何東西。
- Rendering 被擋下（`BaseName` 非法、Script 驗證不過）→ Log `Update aborted`；`txtTextContent` 與比較基準都不動，按鈕維持可用。
  **先 Rendering、成功才反寫**，兩邊才不會一邊更新了、另一邊沒有。
- 來源是 **`SectionModel`，不是 Script**。反寫是 Analysis 的反向，兩者對稱；
  而且候選值的逐項說明只存在 `SectionModel` 裡，繞經 Script 就會掉。
- 反寫會**覆蓋** `txtTextContent` 原本的文字（包含舊式註解的寫法），換成結構化註解的格式。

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
; Option:{FCT|RUNIN|AFT}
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
- 氣泡提示用**獨立**的 `ttCopied`（`IsBalloon = true`）。不能直接改 `ttKeyInfo`，那會連帶把 Label 的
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
→ Location → Size → Anchor
```

`AutoSize` 必須早於 `Size`（不然尺寸被自動縮放蓋掉），`Minimum`/`Maximum` 必須早於 `Value`（不然初始值被夾掉），
`Anchor` 必須晚於 `Location`/`Size`（先有邊界才算得出錨點距離）。
用白名單而不是「全部 `ShouldSerialize` 的屬性」：後者會連 `Font` 這類不該跟著跑的東西一起搬走。

`Anchor` 是 2026-08-28 刻意加進白名單的：輸入控制項的 `Top | Left | Right` 要跟著貼進設計工具，
與 Preview、產出的 Designer 一致。`Dock` **不在**白名單內（範本來自 Preview，本來也不設 Dock），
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

按鈕只在「按下去會得到不同結果」時才可用。全部集中在 `MainForm.UpdateCommandState()`：

| 控制項 | 啟用條件 |
|---|---|
| `tbAnalysisResult` | `_model != null` **或** `_script != null` |
| `btnAnalysis` | `txtTextContent` 與上一次 Analysis／Update 時的內容**不同** |
| `btnUpdate` | `HasPendingChanges()`：有 model，且下列任一與基準不同——model 反寫的 ini 文字、`Namespace`、`BaseName` |

狀態走一遍：

| 時機 | tbAnalysisResult | btnAnalysis | btnUpdate |
|---|---|---|---|
| 剛啟動（`txtTextContent` 空白） | 停用 | 停用 | 停用 |
| 在 `txtTextContent` 貼入 ini | 停用 | **可用** | 停用 |
| 按 Analysis 成功 | **可用** | 停用 | 停用 |
| 在 dgv 改了值／Type，或改 Namespace／BaseName | 可用 | 停用 | **可用** |
| 又改回原值 | 可用 | 停用 | 停用 |
| 按 Update 成功 | 可用 | 停用 | 停用 |
| 又去改 `txtTextContent` | 可用 | **可用** | 依 dgv 而定 |
| Analysis 失敗（解析不出 Section） | 停用（Script 一併清掉） | 停用（同一份文字再分析也是失敗） | 停用 |
| 沒 Analysis，直接 File ▸ Load Script | **可用**（Editor 是空的） | 依 `txtTextContent` 而定 | 停用 |

**比較基準**（`ResetChangeBaseline`）在 Analysis 結束（成功或失敗）與 Update 成功時重設：記下當下的 `txtTextContent`、
`IniWriter.Write(_model)`、`Namespace`、`BaseName`。

- **比內容，不記旗標**：改回原值按鈕就會自己變回停用。
- **btnUpdate 以 `IniWriter.Write` 的產物比較**，而不是逐欄比 `KeyModel`：反寫不會寫出的欄位
  （例如非 Enum 時的 Options、非數值型別的 Min/Max）對 Script 也沒有影響，改了也不該讓按鈕亮起來。
- **Namespace／BaseName 也算**：它們不在 ini 裡，但會改變產出的 Script，而 Update 是讓它們生效的唯一途徑。
- **下拉一選就算**：Type 與 Enum／Bool 的 Content 在 `CellValueChanged` 就寫回 model，按鈕立刻反映；
  文字格要等編輯結束（`CellEndEdit`）。
- **紅格不影響啟用**：有紅格時 btnUpdate 照樣可用，按下去才 Log ERROR 擋下——按鈕只回答「有沒有改」，不回答「改得對不對」。
- 重新整理的時機：建構子、三個文字框的 `TextChanged`、dgv 的 `CellValueChanged` / `CellEndEdit`、`RefreshRows` 結束、
  Analysis、Update、`SetScript`（Rendering 或 Load Script）。

---

## 附錄：決策紀錄

以下為釐清過程中做出的取捨，記下來避免日後重複討論：

| 議題 | 決定 | 被否決的選項 |
|---|---|---|
| Generator 輸出 | UserControl 三檔 | Designer 片段、PNG、JSON |
| 檔案拆法 | `.cs` + `.Designer.cs` + `Presenter.cs` | 單檔、四檔、加 `.resx` |
| UserControl 基底 | `UserControl`（內含 GroupBox） | 直接繼承 `GroupBox` |
| UserControl 對外 | 只有 Update/Get 方法 | 強型別 property、string property |
| 控制項可見度 | 維持 `private` | 改 `internal`、公開控制項 property |
| Invoke 讀值寫法 | `Action` + 局部變數 | `Func<T>` 回傳 |
| Presenter 取得控制項 | 不取，方法住在 UserControl | 建構子注入控制項、`_view.CtrlProperty` |
| Enum 候選來源 | 註解 `{a\|b\|c}` + dgv 手動覆寫 | 只有註解、只有手動 |
| enum 成員大小寫 | PascalCase + `ignoreCase` 解析 | 照 ini 原字、`[Description]` 標註 |
| Label 文字 | 拆詞加空格 | 原始 key、PascalCase、用註解 |
| Int 範圍 | dgv 加 Min/Max 兩列 | 寫死 int 全範圍、註解語法、改用 TextBox |
| Bool 渲染 | 保留 Label，CheckBox 不帶文字 | CheckBox 自帶文字、改用 ComboBox |
| 多 Section | 取第一個，其餘 Log 警告 | 擋下報錯、全部解析可切換 |
| 驗證時機 | `CellValidating` 即時標紅 | 按鈕時才驗、寬容處理 |
| Bool 推斷候選 | 只認 true/false/yes/no | 含 `0`/`1`（會吃掉 Int 的推斷機會）、依註解關鍵字區分 |
| Preview 性質 | 可互動真控制項，不回寫 dgv | 雙向綁定、唯讀置灰 |
| 輸出方式 | `FolderBrowserDialog` + 覆寫確認 | `SaveFileDialog`、程式碼預覽分頁、備份後覆寫 |
| Log | 只寫 `rtxLogBox` | 同時寫檔、加右鍵選單 |

### 2026-08-21 修訂：Script 中間層

| 議題 | 決定 | 被否決的選項 |
|---|---|---|
| ~~按鈕依賴~~ | **改為**：Generator 依賴 Script（由 Rendering 產生或由檔案載入） | ~~Rendering / Generator 互不依賴，各自讀 dgv~~ |
| Script 格式 | JSON（`Newtonsoft.Json`） | XML、INI 風格自訂 DSL、C# object initializer |
| Script 自足程度 | 全部推導完畢（識別字、座標、enum 成員都寫死） | 只存資料、產碼時再推導 |
| Script UI | 新增 `tpScript` 分頁，唯讀顯示 + Load/Save 按鈕 | 可直接編輯的文字框、完全不上 UI 只做檔案 |
| 手動調整途徑 | Save → 外部編輯器 → Load | 分頁內直接編輯 |
| Preview 資料來源 | 從 Script 畫（順便驗證自足性） | 從 dgv 畫、從 SectionModel 畫 |
| Rendering 職責 | 一鍵：產 Script + 畫 Preview | 拆成兩顆按鈕、切分頁時自動重畫 |
| Script vs Config 不一致 | Script 為唯一真相，不比對、不警告 | 比對後 WARN、以 Config 為準、擋下 |
| Script 驗證強度 | 比 dgv 那組更嚴（加識別字合法性與重名檢查） | 沿用同一組、信任檔案不驗 |
| `LayoutMetrics` / `NamingHelper` 使用者 | 只有產 Script 那一步用；Generator 不得呼叫 | 兩邊都用（會讓 Script 不自足） |
| 控制項高度 | 逐一量自然高度寫進 Script | 統一固定列高（WinForms 會忽略，腳本數字等於謊報） |
| 列距 | `上一列控制項高度 + RowMargin(6)` | 固定 RowHeight |
| Label 對齊 | 與同列控制項共用中線 | 與控制項同 Y、固定列高切分 |
| UserControl 與 GroupBox | 完全貼齊（`(0,0)` + `Padding 0` + 同尺寸） | 外圍再留 Pad |
| 外框到內容距離 | 左右下 10px；上緣用 `Margin.Top = 3` | 四邊都 10px（標題下方會過鬆）、四邊都 3px |

### 2026-08-24 修訂：ToPlain / Double / 適用性 / Copy

| 議題 | 決定 | 被否決的選項 |
|---|---|---|
| ini 註解結構的欄位 | `Name` / `Description` / `Type` / `Option`(+子項) / `Min` / `Max` | 另設 `Comment` 區塊（與 `Description` 重複） |
| 註解結構方向性 | 雙向：Analysis 優先解析，ToPlain 產出 | 只寫不讀（型別與範圍會在下次 Analysis 掉光） |
| `; Name:` 語意 | Label 顯示名，覆寫 `LabelText` | 只是重複 key 名、當成 PropertyName |
| Option 逐項說明 | 只存 `KeyModel`，ToPlain 原樣寫回 | 進 Script 並產成 enum 成員的 XML 註解、乾脆不做 |
| ToPlain 輸出位置 | 左側新增 `Plain` 分頁，唯讀 `txtPlain` | 覆寫 `txtTextContent`（吃掉原始輸入）、直接存檔 |
| ToPlain 資料來源 | `SectionModel` | Script（帶不動 Option 逐項說明） |
| Type 切換的視覺 | 隱藏整列 | 沿用置灰（說不清「這型別沒有這個概念」） |
| 適用性規則放哪 | 集中在 `KindRules` | dgv／ToPlain／驗證各寫一份 |
| Double 的控制項 | NumericUpDown + `DecimalPlaces` | TextBox 加驗證、TrackBar |
| Double 小數位數 | 由值的字面值推，1–6 位 | 固定 2 位、在 dgv 多開一列讓人填 |
| Double 無界值 | model 用 `±Infinity`，Script 寫 `null`，控制項退回 `1e15` | 寫 `±Infinity` 進 JSON（讀不回來）、用 `decimal.MaxValue`（按鍵即溢位） |
| Script 的 `Min`/`Max` 型別 | `double?` | 保留 `int?` 再加一組 double 欄位 |
| Analysis 之後 | 自動 Rendering，但不切分頁 | 完全不自動、自動且跳到 Preview |
| Copy 的序列化 | 開離線 `DesignSurface` 當主機 | 直接 `new CodeDomComponentSerializationService()`（屬性全丟） |
| Copy 的控制項來源 | `GroupBoxRenderer` 畫範本再抄屬性 | 為 Copy 另寫一套建構邏輯、直接撈 Preview 上的活實例 |
| Copy 抄哪些屬性 | 有序白名單 | 全部 `ShouldSerialize` 為真的屬性（會搬走 Font／Anchor） |
| 已複製提示 | 獨立的 `ttCopied` 氣泡 | 改 `ttKeyInfo`（會波及 Label tooltip）、MessageBox、只寫 Log |
| 控制項命名 | 一律取有意義的名字，欄位名與 `Name` 字串一致 | 留 VS 給的 `tabPage1` / `splitContainer1` |
| 分頁與其內部版面 | `tpConfig` / `tlpConfigBody` | `tpConfig` / `tlpConfig`（只差一個字母，易看錯） |
| `btnCopy` 的位置 | Preview 分頁自己的工具列 | 共用動作列（與它複製的東西隔開了） |
| 驗證失敗時 | 只標紅，不設 `e.Cancel` | 擋下離開編輯（會把人鎖死在修不好的格子裡） |
| Enum 尚無 Options 時的 Content | 文字框，保留原值 | 空的 ComboBox cell（選不到東西又清掉原值） |
| 重驗範圍 | 改 Type／Options／Min／Max 後重驗整組可見列 | 只驗剛編輯完的那一格（紅底會過期） |

### 2026-08-28 修訂：Anchor / 選資料夾對話框

| 議題 | 決定 | 被否決的選項 |
|---|---|---|
| 輸入控制項伸縮 | `Anchor = Top \| Left \| Right`，Preview／Designer／Copy 三邊一致 | 不設 Anchor（宿主拉寬時欄位不跟著變寬） |
| Label 伸縮 | 不設 Anchor | 跟輸入控制項一起拉寬 |
| 產出的 GroupBox | `Dock = Fill` | 固定尺寸 |
| Anchor 設定時機（Preview／Copy） | `Location`/`Size` 之後 | 之前（錨點距離照舊邊界算） |
| Copy 白名單 | 加入 `Anchor`（排最後） | 維持排除 `Anchor` |
| 選輸出目錄 | Vista 風格 `FolderSelectDialog` | `FolderBrowserDialog`（只有樹狀清單，不能貼路徑） |

### 2026-11-09 修訂：UI 重排 / Export 確認 / Type 立即生效 / 單一 exe

| 議題 | 決定 | 被否決的選項 |
|---|---|---|
| ~~Rendering 職責~~ | **改為**：沒有按鈕，只在 Analysis 結束時自動執行 | ~~一鍵按鈕：產 Script + 畫 Preview~~ |
| 產碼按鈕 | 改名 **Export**，放 Preview 分頁工具列右側 | 共用動作列 `pnlResultTools`（已拆除） |
| Export 前確認 | `MessageBox`（OK／Cancel）列出三檔、各檔內容、Namespace、欄位數，選目錄之前跳 | 直接開選目錄對話框（不知道會寫出什麼） |
| Load／Save Script | 主選單 `File` | Script 分頁上的工具列按鈕 |
| Script 顯示位置 | Config 分頁內的子分頁（Editor／Script） | `tbAnalysisResult` 的第三個分頁 |
| ToPlain 按鈕位置 | Config 分頁底部靠右 | 左側來源工具列（與 Analysis 並排） |
| Type 切換生效時機 | 下拉一選就提交並重建表格 | 離開 cell 才生效（選完畫面沒反應） |
| 編輯事件中重建表格 | `BeginInvoke` 延到事件結束後，先挪開游標再換 cell／隱藏列 | 事件內直接改 `CurrentCell` 再 `catch` 吞例外（列的顯示／隱藏整段失效） |
| 發佈形式 | Costura 內嵌成單一 exe | 隨 exe 附帶參考 DLL |

### 2026-11-09 修訂（二）：Update / 依內容啟用

| 議題 | 決定 | 被否決的選項 |
|---|---|---|
| ~~ToPlain 輸出位置~~ | **改為**：Update 反寫回 `txtTextContent`，拿掉 `Plain` 分頁 | ~~左側 `Plain` 分頁，唯讀 `txtPlain`~~ |
| dgv 修改怎麼進 Script | Update：先 Rendering，成功才反寫並重設基準 | 補回 Rendering 按鈕；先反寫再 Rendering（失敗時兩邊不一致） |
| 按鈕啟用依據 | 內容與基準比較（改回原值即停用） | 「改過」旗標（改回原值仍亮著） |
| btnUpdate 的比較對象 | `IniWriter.Write(_model)` + Namespace + BaseName | 逐欄比 `KeyModel`（不影響產出的欄位也會讓按鈕亮）；不含 Namespace／BaseName（改了無法生效） |
| 只 Load Script 時的 tbAnalysisResult | 有 model **或** Script 就啟用 | 嚴格依 model（Load Script 後無法 Preview／Copy／Export）；只停用 Config 分頁 |
| 有未 Update 的修改時按 Analysis | 先跳 YesNo 確認 | 不確認直接覆蓋；dgv 有修改時也開放 Analysis 當「還原」 |
| 紅格與 btnUpdate | 照樣可用，按下才擋 | 有紅格就停用（看不出為什麼按不了） |
| Analysis 失敗時的舊 Script | 清掉（Preview／Copy／Export 一起失效） | 保留（會對著上一份 ini 的內容動作） |
| 四個 VS 預設名 | `tlpConfigPage` / `tbConfigView` / `pnlConfigTools` / `pnlExportTools` | 保留預設名 |
