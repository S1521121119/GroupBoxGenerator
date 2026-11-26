# ini 註解撰寫規範（IniComment）

這份文件說明**這套 ini 檔的註解該怎麼寫**。

一般的 ini 註解只是給人看的文字；這裡的註解多了一層**結構**，用來描述每個 key 的顯示名稱、
說明、型別、可選值、數值範圍，以及是否顯示、是否唯讀，讓工具能解析出來。

---

## 1. TL;DR

```ini
; Section description. Plain text, written above [ ].
[General]

; Name: PA Minimum Voltage
; Description:
;   PA minimum voltage.
;   Lower limit of the measurement.
; Type: Double
; Min: 0
; Max: 5
Voltage_PA_min=3.14

; Name: Connection Type
; Description:
;   Connection type.
; Type: Enum
; Option: {mock|real|sim}
;   mock : (*)Mock data.
;   real : Real device.
;   sim  : Simulator.
type=mock

; Name: Station Id
; Description:
;   Provided by the production line.
; Type: Text
; ReadOnly: True
stationId=FCT01
```

重點只有三句話：

1. 註解一律以 `;` 開頭，寫在它所描述的 key 的**正上方**。
2. 第一行非空白的註解必須是 `Name:`，整段註解才會被當成結構化格式。
3. 之後依序寫 `Description` / `Type` / `Option` / `Min` / `Max` / `Visible` / `ReadOnly`，用不到的區塊直接省略。

---

## 2. 基本規則

| 規則 | 說明 |
|---|---|
| 註解符號 | 只認 `;`。`#` 不是註解符號 |
| 語言 | 註解與設定值一律使用**英文**。`IniFile` 讀檔時沒有指定編碼，設定檔若被存成沒有 BOM 的格式，中文會在程式下次寫入時變成 `?` |
| 位置 | 描述某個 key 的註解要寫在**該 key 的上方**；描述 Section 的註解寫在 `[SectionName]` 上方 |
| 縮排 | `;` 之後的縮排**影響解析**：區塊起始行縮排一格（`; Name: ...`），續行縮排三格（`;   ...`），續行一定要比區塊起始行縮得深。`Option` 的候選值剛好與關鍵字同名時（如 `{Min|Max}`），就是靠較深的縮排把 `;   Max : ...` 認成逐項說明，而不是新的 `Max` 區塊 |
| 空白註解行 | `;` 後面沒有內容的行會被忽略，不會中斷區塊 |
| 預設值標記 | 使用 `(*)`，標註於說明文字前面，如 `One : (*)One stop bit.` |

Section 的註解**沒有結構**，就是幾行普通文字，寫什麼都可以。
以下第 3 節之後談的全部是 **key 的註解**。

---

## 3. 八個區塊

一段 key 註解由最多八個區塊組成，**順序固定**如下：

| 區塊 | 意義 | 何時要寫 |
|---|---|---|
| `Name` | 這個 key 給人看的顯示名稱 | **必寫**，且必須是第一個區塊 |
| `Description` | 說明文字，可多行 | 有話要說就寫 |
| `Type` | 值的資料型別 | **必寫** |
| `Option` | 可選值清單與逐項說明 | 只有 `Type: Enum` 需要 |
| `Min` / `Max` | 數值上下限 | 只有 `Type: Int` 或 `Double` 需要，且真的有限制才寫 |
| `Visible` | 是否呈現給使用者，預設 `True` | 只有不顯示時才寫 `; Visible: False` |
| `ReadOnly` | 是否唯讀：使用者看得到但改不了，預設 `False` | 只有唯讀時才寫 `; ReadOnly: True` |

### 區塊怎麼分辨

- **區塊起始行**＝上表八個關鍵字之一，緊接一個冒號，冒號後空一格再接值。例：`; Type: Int`、`; Option: {a|b}`。
- **其餘每一行**都算是**上一個區塊的續行**，會被接在該區塊內容後面。續行要比區塊起始行縮得深。
- 縮排與區塊起始行同層、又長得像 `Xxx:` 的行（例如 `; Note: ...`），會被工具回報為疑似規範外的區塊。

```ini
; Description:
;   First line.
;   Second line.        ← 沒有以關鍵字開頭，所以還是 Description 的內容
; Type: Text            ← 遇到關鍵字，Description 結束，換 Type
```

---

## 4. 各區塊的寫法

### 4.1 `Name` — 顯示名稱（必寫）

```ini
; Name: Station Id
```

- **一段結構化註解一定從 `Name:` 開始。** 如果第一行非空白的註解不是 `Name:`，
  整段註解會被當成沒有結構的普通文字（全部當作說明）：所有區塊都不生效，型別改由值推斷，
  只有文字中的 `{a|b|c}` 仍會被抽出來當候選值。
- 只取**第一行**，多行沒有意義。

### 4.2 `Description` — 說明文字

```ini
; Description:
;   Station identifier.
;   Provided by the production line. Do not edit by hand.
```

- 可以多行，逐行接續；空白行會被略過。
- 也可以寫成一行：`; Description: Station identifier.`。
- ⚠️ **續行不要以八個關鍵字加冒號開頭**，否則會被誤判成新區塊：

  ```ini
  ; Description:
  ;   Max: decided by the equipment.                 ← 錯！這行會被當成 Max 區塊
  ;   The upper limit is decided by the equipment.   ← 這樣寫才安全
  ```

### 4.3 `Type` — 資料型別

```ini
; Type: Double
```

只認以下五個字（不分大小寫），只取第一行：

| Type | 值的樣子 | 用途 |
|---|---|---|
| `Text` | 任意文字 | 一般字串 |
| `Int` | 整數，如 `0`、`-5`、`99` | 整數設定值 |
| `Double` | 小數，如 `3.14`、`0.5` | 浮點設定值 |
| `Bool` | `true` / `false` | 開關 |
| `Enum` | 幾個固定字串擇一，如 `mock` | 需要搭配 `Option` |

- 寫了無法辨識的字（例如 `; Type: Integer`、`; Type: String`）不會報錯，但也不會生效。
- **`Type: Bool` 不寫 `Option`**。兩個值各代表什麼行為，在 `Type: Bool` 之後逐行寫 `false :`、`true :`（`false` 在前），預設值和 Enum 一樣以 `(*)` 標在說明文字前面：

  ```ini
  ; Name: Enable Trace
  ; Description:
  ;   Whether to output trace messages.
  ; Type: Bool
  ;   false : (*)No output.
  ;   true  : Output.
  enableTrace=false
  ```

  ⚠️ 上例的 `false : ...`、`true  : ...` 不是以八個關鍵字開頭，所以是 `Type` 區塊的續行，不會被當成新區塊。型別只看 `Type` 的第一行；這兩行由工具另外讀取，取得兩個值的說明與 `(*)` 預設值，所以格式要照寫（`值 : 說明`，只能是 `false` / `true`）。

### 4.4 `Option` — 可選值（只用於 `Type: Enum`）

```ini
; Option: {FCT|RUNIN|AFT}
;   FCT   : (*)Functional test.
;   RUNIN : Burn-in.
;   AFT   : Final test.
```

- **候選清單**寫在大括號裡，用 `|` 分隔，和其他區塊一樣冒號後空一格：`; Option: {a|b|c}`。
- **逐項說明**寫成 `候選值 : 說明`，一行一個。
- 使用 `(*)` 標註預設選項，標在說明文字前面。
- **逐項說明的冒號要垂直對齊。** 同一段 `Option` 內，把每個候選值用空白補到最長的那一個，
  再空一格接冒號，讓所有 `:` 落在同一欄。

  ```ini
  ; Option: {None|One|Two|OnePointFive}
  ;   None         : No stop bit.
  ;   One          : (*)One stop bit.
  ;   Two          : Two stop bits.
  ;   OnePointFive : 1.5 stop bits.
  ```

### 4.5 `Min` / `Max` — 數值範圍（只用於 `Type: Int` / `Double`）

```ini
; Min: 0
; Max: 5
```

- 只取第一行。
- 數字一律用**英文寫法**：小數點是 `.`，不能有千分位逗號。
- **沒有限制就不要寫**；只有下限或只有上限時，只寫有限制的那一個。

### 4.6 `Visible` / `ReadOnly` — 顯示與唯讀（所有型別皆可用）

```ini
; Visible: False
; ReadOnly: True
```

- `Visible`：是否呈現給使用者。預設 `True`，**只有 `False` 時才寫**。
- `ReadOnly`：是否唯讀，也就是使用者看得到但改不了。預設 `False`，**只有 `True` 時才寫**。
  適合由程式或產線決定、只供檢視的值。
- 只取第一行。值寫 `True` / `False`；解析時也接受 `yes` / `no` / `1` / `0`，不分大小寫。讀不出來的值等同沒寫。

```ini
; Name: Station Id
; Description:
;   Provided by the production line.
; Type: Text
; ReadOnly: True
stationId=FCT01
```

---

## 5. 快速檢查清單

寫完一段 key 註解，對照這幾點：

- [ ] 註解就貼在對應 key 的上方
- [ ] 第一行是 `Name:`
- [ ] 區塊順序是 `Name` → `Description` → `Type` → `Option` → `Min` → `Max` → `Visible` → `ReadOnly`
- [ ] `Type` 是 `Text` / `Int` / `Double` / `Bool` / `Enum` 其中之一
- [ ] `Type: Enum` 有配 `Option: {...}`；其他型別沒有多寫 `Option`
- [ ] `Min` / `Max` 只出現在 `Int` / `Double`，而且真的有限制才寫
- [ ] `Description` 的續行沒有以八個關鍵字加冒號開頭
- [ ] `Visible` 只在 `False` 時寫，`ReadOnly` 只在 `True` 時寫
- [ ] 如果有 `Option`，要有唯一一項標註 `(*)` 的預設選項
- [ ] `Type: Bool` 沒有寫 `Option`；`Type` 之後依序寫 `false :`、`true :`，預設值以 `(*)` 標在說明文字前面
- [ ] `Option` 的逐項說明已把冒號垂直對齊（補到最長的候選值，再空一格接 `:`）

---

## 6. 在 C# 中產生註解

程式在讀取設定的方法（`LoadSetting`）中，讀完值之後以 `IniFile` 寫入註解：

```csharp
iniFile.WriteSectionComment(section, comment);    // section 註解
iniFile.WriteKeyComment(section, key, comment);   // key 註解
```

傳入的字串**不含** `;`，`IniFile` 會自動在每一行前面加上 `;`。

### 6.1 組字串的規則

- 註解一律使用**英文**（原因見第 2 節）。
- 每一行以一個空白開頭（`" Name: ..."`），續行以三個空白縮排（`"   ..."`）。
- 行與行之間以 `\r\n` 連接。
- 先把每段 key 註解存成區域變數（`var xxxComment = ...;`），再依序呼叫 `WriteKeyComment`。
- `Option` 的候選值與逐項說明一律以 `nameof(EnumType.Member)` 組出來，列舉改名時註解會跟著動。
- 數值上下限寫成 `Min` / `Max`，不要只寫在 `Description` 裡。

### 6.2 各型別範例

**Bool**

```csharp
var enableComment =
    " Name: Enable Serial Number Input\r\n" +
    " Description:\r\n" +
    "   The source of the serial number.\r\n" +
    " Type: Bool\r\n" +
    "   false : (*)Use the Default key below.\r\n" +
    "   true  : Prompt user input dialog.";
```

- Bool 不寫 `Option`；兩個值的說明行寫在 `Type: Bool` 之後，`false` 在前，預設值以 `(*)` 標在說明文字前面。

**Text**

```csharp
var defaultComment =
    " Name: Default Serial Number\r\n" +
    " Description:\r\n" +
    "   Serial number used when input is disabled.\r\n" +
    " Type: Text";
```

**Int（值有特殊意義）**

```csharp
var lengthComment =
    " Name: Serial Number Length\r\n" +
    " Description:\r\n" +
    "   The required length of the serial number.\r\n" +
    "   -1 : The length is not limited.\r\n" +
    "   >0 : The input must be exactly this length.\r\n" +
    "   Any other value (0 or below -1) is invalid.\r\n" +
    " Type: Int";
```

- 值有特殊意義、沒有單純上下限的 Int，把每個值的意義寫在 `Description`，不寫 `Min` / `Max`。

組好之後依序寫入，section 與 key 名稱以 `nameof` 取得：

```csharp
iniFile.WriteKeyComment(nameof(Xxx_Setting), nameof(Xxx_Setting.Enable), enableComment);
iniFile.WriteKeyComment(nameof(Xxx_Setting), nameof(Xxx_Setting.Default), defaultComment);
iniFile.WriteKeyComment(nameof(Xxx_Setting), nameof(Xxx_Setting.Length), lengthComment);
```

**Int（有上下限）**

```csharp
var logLevelComment =
    " Name: Log Level\r\n" +
    " Description:\r\n" +
    "   0 turns logging off; a larger number is more verbose.\r\n" +
    " Type: Int\r\n" +
    " Min: 0\r\n" +
    " Max: 5";
```

**Enum**

```csharp
var defaultModeComment =
    " Name: Default Mode\r\n" +
    " Description:\r\n" +
    "   The mode used when input is disabled, and the initial selection of the dialog.\r\n" +
    " Type: Enum\r\n" +
    $" Option: {{{nameof(XxxMode.Normal)}|{nameof(XxxMode.Fast)}}}\r\n" +
    $"   {nameof(XxxMode.Normal)} : (*)Run every step.\r\n" +
    $"   {nameof(XxxMode.Fast)}   : Skip the optional steps.";
```

寫進 ini 之後：

```ini
; Name: Default Mode
; Description:
;   The mode used when input is disabled, and the initial selection of the dialog.
; Type: Enum
; Option: {Normal|Fast}
;   Normal : (*)Run every step.
;   Fast   : Skip the optional steps.
DefaultMode=Normal
```

**唯讀（ReadOnly）**

```csharp
var stationIdComment =
    " Name: Station Id\r\n" +
    " Description:\r\n" +
    "   Provided by the production line.\r\n" +
    " Type: Text\r\n" +
    " ReadOnly: True";
```

- `Visible` / `ReadOnly` 寫在所有區塊的最後，順序是 `Visible` 在前、`ReadOnly` 在後。

### 6.3 Section 註解

Section 註解沒有結構，寫一句說明這個 section 控制什麼即可：

```csharp
iniFile.WriteSectionComment(nameof(Xxx_Setting),
    " Controls how the serial number is obtained at test start.");
```

### 6.4 常見錯誤

| 錯誤寫法 | 問題 | 正確寫法 |
|---|---|---|
| `" Option: Normal, Fast"` | 沒有大括號，不會被解析成候選清單 | `" Option: {Normal|Fast}"` |
| `Option` 寫在逐項說明之後 | 逐項說明變成上一個區塊的續行 | 先 `Option: {...}`，再逐項說明 |
| `(*)` 標在說明文字後面，如 `Normal : Run every step. (*)` | `(*)` 要緊接在說明文字前面 | `Normal : (*)Run every step.` |
| Bool 寫了 `Option: {true|false}` | Bool 不寫 `Option` | 在 `Type: Bool` 之後寫 `false : (*)...` / `true : ...` |
| Bool 的 `false :` / `true :` 寫在 `Description` 裡 | 與規範的區塊位置不一致 | 寫在 `Type: Bool` 之後，`false` 在前 |
| `" Type: Integer"`、`" Type: String"` | 不是合法型別，等同沒寫 | `Int`、`Text` |
| `"   Must be 1 or greater."` 而沒有 `Min` | 下限沒有結構化，工具讀不到 | 加 `" Min: 1"` |
| 選項字串寫死 `"Normal"` | 列舉改名後註解不會跟著改 | `nameof(XxxMode.Normal)` |
