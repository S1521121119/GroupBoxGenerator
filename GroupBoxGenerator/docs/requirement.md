# GroupBoxGenerator 規格書

> 本檔為定案規格。實作步驟與驗證方式見 [implementation-plan.md](implementation-plan.md)。
> 新開對話時，請先讀這兩份檔案再動工。
>
> 定案日期：2026-08-21

---

## 0. 目標環境

.NET Framework 4.8 / WinForms / C# 7.3。

ini 解析用 `ini-parser 2.5.2`（已還原於 `packages\ini-parser.2.5.2\lib\net20\INIFileParser.dll`，csproj 已參考）。

已驗證可用 API：

- `IniParser.StringIniParser.ParseString(string)` → `IniData`（不需寫暫存檔）
- `IniParser.Parser.IniDataParser`：`Configuration`、`HasError`、`Errors`
- `IniParser.Model.SectionData`：`SectionName`、`Comments`、`LeadingComments`、`TrailingComments`、`Keys`
- `IniParser.Model.KeyData`：`KeyName`、`Value`、`Comments`
- `IniParser.Model.Configuration.IniParserConfiguration`：`CommentString`、`CommentRegex`、`ThrowExceptionsOnError`、`SkipInvalidLines`、`CaseInsensitive`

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
2. `StringIniParser.ParseString(txtTextContent.Text)` 解析（`ThrowExceptionsOnError = false`、`SkipInvalidLines = true`，解析錯誤逐條寫 Log）。
3. **只取第一個 Section**；其餘逐條 `WARN ignored section: {name}`，不擋流程。
4. `txtSectionName` ← SectionName；`txtSectionComment` ← Section 註解（`LeadingComments` + `Comments` 合併，去掉 `;` 前綴，唯讀）。
5. `lstKeyList` ← Key 清單。選取項目 → 刷新 `dgvValueProperty`。

---

## 2. 型別推斷

推斷順序 **Enum → Bool → Int → Text**：

| Type | 推斷條件 | 渲染控制項 | 前綴 |
|---|---|---|---|
| Enum | Key 註解含 `{a\|b\|c}` 結構 | ComboBox（`DropDownList`） | `cmb` |
| Bool | 值為 true/false/0/1/yes/no（忽略大小寫） | CheckBox | `chk` |
| Int | `int.TryParse` 成功 | NumericUpDown | `nud` |
| Text | fallback | TextBox | `txt` |

### Enum 候選值來源（兩條路都保留）

- regex 掃 Key 註解抓 `{...|...|...}`，忽略大括號內外的空白與其他文字。
  `; 連線型態 { mock | real |sim } 預設 mock` → 候選 `mock`/`real`/`sim`，Comment 顯示 `連線型態 預設 mock`。
- 抓到的候選填進 dgv `Options` 列作為預設，使用者可手動增刪改。

**Rendering 與 Generator 一律以 dgv 當下內容為準**，不回頭讀 ini。改 ini 後重按 Analysis 等同重載預設值。

---

## 3. dgvValueProperty：屬性表（2 欄 `Property` / `Value`）

| Property | 可編輯 | 說明 |
|---|---|---|
| KeyName | 唯讀 | ini 原始 key |
| Type | ComboBox cell | Text / Int / Bool / Enum |
| Options | 逗號候選清單 | 非 Enum 時置灰 |
| Min | 文字 | 非 Int 時置灰。預設 `int.MinValue` |
| Max | 文字 | 非 Int 時置灰。預設 `int.MaxValue` |
| Content | 依 Type | Enum→ComboBox cell（來源 Options）／Bool→ComboBox cell（True/False）／其餘→文字 |
| Comment | 唯讀 | ini 註解（已去除 `{a\|b\|c}` 片段） |

範例（Type = Enum 時）：

```
| Property | Value          |
|----------|----------------|
| KeyName  | type    (唯讀) |
| Type     | Enum      (v)  |
| Options  | mock,real,sim  |
| Min      | —       (置灰) |
| Max      | —       (置灰) |
| Content  | mock      (v)  |
| Comment  | 連線型態 (唯讀)|
```

### 驗證

**`CellValidating` 即時驗**，不合法的 cell 轉紅底 + 設 `ErrorText`（hover 可看訊息），同時 Log 一筆。按 Rendering / Generator 時若仍有紅格則擋下。

驗證項目：

- Type=Enum 但 Options 空
- Min > Max
- Min/Max 非合法 int
- Type=Enum 時 Content 不在 Options 清單中
- Content 無法轉成 Type 對應型別

---

## 4. Rendering（btnRendering）

- `tpPreview.Controls.Clear()` 後重畫，並切換到 `tpPreview`。**與 Generator 互不依賴**，兩者各自直接讀 dgv。
- 建立**可互動的真控制項**（可打字、可下拉、可 hover 看 tooltip）。改動不回寫 dgv。
- GroupBox.Text = Section 名。
- 每列：Label（右對齊）+ 對應輸入控制項。
- **Label.Text = camelCase 拆詞加空格**（`lastMacAddress` → `Last Mac Address`）。
- **Bool**：保留 Label，CheckBox 本身 `Text = ""`（純勾選方塊），排版與其他列對齊。

### Label tooltip

共用一個 `ToolTip` 元件，滑鼠移入 Label 時顯示：

```
Key Name: {原始 ini key}
Comment: {註解}
```

無註解時只留 `Key Name:` 那一行。

### 尺寸

Label 寬用 `TextRenderer.MeasureText` 取所有 Label 的最大值；其餘為常數。

```
Pad = 12; RowHeight = 26; CtrlWidth = 160; LabelGap = 8; TitleHeight = 22

LabelWidth      = max(MeasureText(每個 Label))
GroupBox.Width  = Pad*2 + LabelWidth + LabelGap + CtrlWidth
GroupBox.Height = TitleHeight + Pad + RowHeight * KeyCount + Pad
```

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

## 5. Generator（btnGenerator）

**流程**：讀 dgv → 驗證 → `FolderBrowserDialog` 選目錄 → 若有同名檔則 `MessageBox` 列出並問是否覆寫 → 寫三個檔 → Log。

### 產出三檔（namespace 預設 `CustomSetting`）

```
{Base}SettingControl.cs           class {Base}SettingControl : UserControl（Update/Get 方法 + Presenter 建立）
{Base}SettingControl.Designer.cs  InitializeComponent()（版面；內部 GroupBox 欄位 gbx{Base}）
{Base}Presenter.cs                enum {Base}{Key} / class {Base}Setting (POCO) / class {Base}Presenter
```

### 命名推導

Config 分頁提供 `BaseName` 一欄（預設 `PascalCase(Section)`），全部由它推導：

| 角色 | 樣式 | 例（Section=General） |
|---|---|---|
| UserControl | `{Base}SettingControl` | `GeneralSettingControl` |
| POCO | `{Base}Setting` | `GeneralSetting` |
| Presenter | `{Base}Presenter` | `GeneralPresenter` |
| enum | `{Base}{Key}` | `GeneralType` |

### 識別字命名規則（與既有 `MainForm` 一致）

- 控制項欄位：型別前綴 + PascalCase → `lblLastMacAddress` / `txtLastMacAddress` / `nudHostCallLogLevel` / `cmbType` / `chkEnableTrace` / `gbxGeneral`
- 私有資料欄位：`_camelCase` → `_setting`、`_view`、`_presenter`
- 公開成員：PascalCase
- ini key 含非法識別字字元時清成合法識別字，Log 記一筆

### enum 規則

成員 PascalCase（`Mock`/`Real`/`Sim`）；ini → enum 用 `Enum.Parse(type, s, ignoreCase: true)`。

> **已知取捨**：反向 `ToString()` 會把 `mock` 寫成 `Mock`。目前沒有寫回 ini 的路徑所以不影響；日後要加 SaveToIni 再處理。

### 執行緒安全

所有對 UI 元件的讀寫都走 `InvokeRequired` / `Invoke` 遞迴自呼叫的固定結構，**逐 Key 一組方法**，且**一律用 `Action` + 局部變數捱回**（不用 `Func`）。方法住在 UserControl（控制項維持 `private`，**不改 `internal`**）：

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

## 6. Log

- 格式：`$"[{timeStamp:yyyy-MM-dd HH:mm:ss.fff}]\t{line}"`
- **只寫 `rtxLogBox`**，不寫檔。

範例：

```
[2026-08-21 14:03:11.482]	Analysis start
[2026-08-21 14:03:11.495]	Section: General (5 keys)
[2026-08-21 14:03:11.496]	WARN ignored section: Network
[2026-08-21 14:03:11.497]	Analysis done
```

---

## 7. Config 分頁版面

允許重排整個 `tpConfig`：

```
Section   [General       ] (唯讀)
Namespace [CustomSetting ]
BaseName  [General       ]
Comment   [              ] (唯讀、多行)
──────────────────────────────
 Keys           | Property | Value
 [lstKeyList]   | [dgvValueProperty ]
```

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
| Preview 性質 | 可互動真控制項，不回寫 dgv | 雙向綁定、唯讀置灰 |
| 按鈕依賴 | Rendering / Generator 互不依賴 | Generator 先跑 Rendering、未 Rendering 則鎖住 |
| 輸出方式 | `FolderBrowserDialog` + 覆寫確認 | `SaveFileDialog`、程式碼預覽分頁、備份後覆寫 |
| Log | 只寫 `rtxLogBox` | 同時寫檔、加右鍵選單 |
