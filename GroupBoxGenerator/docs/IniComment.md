# ini 註解撰寫規範（IniComment）

這份文件說明**這套 ini 檔的註解該怎麼寫**。

一般的 ini 註解只是給人看的文字；這裡的註解多了一層**結構**，用來描述每個 key 的顯示名稱、
資料型別、可選值與數值範圍。讀完這份文件就能自己寫出（或看懂）合乎規範的註解，
不需要知道任何程式實作。

---

## 1. 一分鐘看懂

```ini
; 這是 Section 的說明，寫在 [ ] 上方，純文字即可
[General]

; Name: PA Minimum Voltage
; Description:
;   PA 最小電壓
;   量測下限
; Type: Double
; Min: 0
; Max: 5
Voltage_PA_min=3.14

; Name: Connection Type
; Description:
;   連線型態
; Type: Enum
; Option:{mock|real|sim}
;   mock: 模擬
;   real: 實機
;   sim: 模擬器
type=mock
```

重點只有三句話：

1. 註解一律以 `;` 開頭，寫在它所描述的 key 的**正上方**。
2. 第一行非空白的註解必須是 `Name:`，整段註解才會被當成結構化格式。
3. 之後依序寫 `Description` / `Type` / `Option` / `Min` / `Max` / `Visible` / `Enable`，用不到的區塊直接省略。

---

## 2. 基本規則

| 規則 | 說明 |
|---|---|
| 註解符號 | 只認 `;`。`#` 不是註解符號 |
| 多個分號 | 行首連續的 `;` 會被一併去掉，`;;; Name: X` 等同 `; Name: X` |
| 位置 | 描述某個 key 的註解要寫在**該 key 的上方**；描述 Section 的註解寫在 `[SectionName]` 上方 |
| 縮排 | `;` 之後的空白與縮排**純粹是排版**，不影響解析。但續行請照範例縮排，比較好讀 |
| 空白註解行 | `;` 後面沒有內容的行會被忽略，不會中斷區塊 |
| 大小寫 | 區塊名稱不分大小寫，`Name:`、`name:`、`NAME :` 都可以 |
| 檔案結尾 | 寫在**最後一個 key 之後**、不屬於任何 key 的註解不會被保留，別把重要資訊寫在那裡 |

Section 的註解**沒有結構**，就是幾行普通文字，寫什麼都可以。
以下第 3 節之後談的全部是 **key 的註解**。

---

## 3. 八個區塊

一段 key 註解由最多八個區塊組成，**順序固定**如下：

| 區塊 | 意義 | 何時要寫 |
|---|---|---|
| `Name` | 這個 key 給人看的顯示名稱 | **必寫**，且必須是第一個區塊 |
| `Description` | 說明文字，可多行 | 有話要說就寫 |
| `Type` | 值的資料型別 | 建議一律寫（沒寫會被自動猜，見第 5 節） |
| `Option` | 可選值清單與逐項說明 | 只有 `Type: Enum` 需要 |
| `Min` / `Max` | 數值上下限 | 只有 `Type: Int` 或 `Double` 需要，且真的有限制才寫 |
| `Visible` | 畫面上要不要顯示這個欄位 | 只有要隱藏時才寫 `False` |
| `Enable` | 畫面上可不可以修改這個欄位 | 只有要禁止修改時才寫 `False` |

### 區塊怎麼分辨

- **區塊起始行**＝上表八個關鍵字之一，緊接一個冒號。例：`; Type: Int`。
- **其餘每一行**都算是**上一個區塊的續行**，會被接在該區塊內容後面。

```ini
; Description:
;   第一行說明
;   第二行說明          ← 沒有以關鍵字開頭，所以還是 Description 的內容
; Type: Text            ← 遇到關鍵字，Description 結束，換 Type
```

- 值可以寫在冒號後面（`; Name: Station Id`），也可以只寫冒號、內容放到下一行
  （`; Description:` 後面接縮排的續行）。兩種寫法都成立，也可以混用。
- 同一個區塊寫了兩次的話，**後面的蓋掉前面的**。不要這樣寫。

---

## 4. 各區塊的寫法

### 4.1 `Name` — 顯示名稱（必寫）

```ini
; Name: Station Id
```

- **一段結構化註解一定從 `Name:` 開始。** 如果第一行非空白的註解不是 `Name:`，
  整段註解會被當成沒有結構的普通文字（見第 6 節），`Type`、`Min`、`Max` 全部失效。
- 只取**第一行**，多行沒有意義。
- 內容可以留空（`; Name:`），此時顯示名稱會由 key 名稱自動拆詞產生，
  例如 `lastMacAddress` → `Last Mac Address`。

### 4.2 `Description` — 說明文字

```ini
; Description:
;   工站編號
;   由產線提供，勿手動修改
```

- 可以多行，逐行接續；空白行會被略過。
- 也可以寫成一行：`; Description: 工站編號`。
- ⚠️ **續行不要以八個關鍵字加冒號開頭**，否則會被誤判成新區塊：

  ```ini
  ; Description:
  ;   Max: 由設備決定        ← 錯！這行會被當成 Max 區塊
  ;   上限由設備決定          ← 這樣寫才安全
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
| `Bool` | `true` / `false` / `yes` / `no`（不分大小寫） | 開關 |
| `Enum` | 幾個固定字串擇一，如 `mock` | 需要搭配 `Option` |

- 寫了無法辨識的字（例如 `; Type: Integer`）＝**等同沒寫**，會退回自動推斷，不會報錯。
- 沒寫 `Type` 時的推斷規則見第 5 節。

### 4.4 `Option` — 可選值（只用於 `Type: Enum`）

```ini
; Option:{FCT|RUNIN|AFT}
;   FCT: 功能測試
;   RUNIN: 老化
;   AFT: 最終測試
```

- **候選清單**寫在大括號裡，用 `|` 分隔：`{a|b|c}`。大括號內外的空白會被去掉，
  `{ mock | real |sim }` 與 `{mock|real|sim}` 等價。重複的候選值只留一個。
- **逐項說明**寫成 `候選值: 說明`，一行一個，順序不拘，也可以只寫其中幾項或全部不寫。
  說明文字是給人看的，不影響其他行為。
- 這些說明只跟在冒號**第一次**出現的位置切開，所以說明本身可以再包含冒號。
- 不含大括號、也不含冒號的行會被忽略。
- 冒號後面接的候選清單也可以寫成 `; Option: {a|b|c}`（有沒有空白都行）。

### 4.5 `Min` / `Max` — 數值範圍（只用於 `Type: Int` / `Double`）

```ini
; Min: 0
; Max: 5
```

- 只取第一行。
- 數字一律用**英文寫法**：小數點是 `.`，不能有千分位逗號。可用正負號與科學記號（`1e3`）。
- 想表達「沒有下限／上限」時，可以寫下列字樣：

  | 意義 | 可接受的寫法 |
  |---|---|
  | 無下限 | `-Inf`、`-Infinity` |
  | 無上限 | `Inf`、`+Inf`、`Infinity` |

  ⚠️ 這幾個字樣**大小寫必須完全照表**。`inf`、`INF`、`-infinity`、`+Infinity` 都認不得，
  會被當成「寫不出來的內容」安靜略過（見下一點）。

- **寫不出來的內容＝沒寫。** 例如 `; Min: 十` 或 `; Max: 1,000` 會被安靜略過，改用預設的無界值。
- 沒寫的時候的預設值：

  | Type | 預設 Min | 預設 Max |
  |---|---|---|
  | `Int` | -2147483648 | 2147483647 |
  | `Double` | 無下限（`-Inf`） | 無上限（`Inf`） |

- 因此**沒有限制就不要寫**，寫了反而是雜訊。

### 4.6 `Visible` / `Enable` — 顯示與可否修改

```ini
; Visible: False
; Enable: False
```

- 只取第一行，值是 `True` 或 `False`（不分大小寫；`yes`／`no`、`1`／`0` 也認得）。
- **預設都是 `True`**，所以只有要關掉時才寫 `False`。
- `Visible: False`：畫面上不顯示這一列（名稱與輸入框都不畫），而且**不佔位置**，下面的欄位會往上補。
- `Enable: False`：畫面上照樣顯示，但輸入框是灰的、不能修改。
- 兩者**只影響畫面**。這個 key 依然是設定的一部分，程式照樣讀得到、寫得進它的值。
- 寫不出來的內容（例如 `; Visible: 隱藏`）＝沒寫，維持 `True`。

---

## 5. 省略區塊時會發生什麼

只有實際寫出來的區塊會被採用，沒寫的各自有預設行為：

| 沒寫的區塊 | 結果 |
|---|---|
| `Name` 的內容留空 | 由 key 名稱拆詞產生顯示名（`lastMacAddress` → `Last Mac Address`） |
| `Description` | 沒有說明 |
| `Type` | 依 key 的值自動推斷，順序為 **Enum → Bool → Int → Double → Text**（見下） |
| `Option` | 沒有候選值 |
| `Min` / `Max` | 套用該型別的無界預設值（見 4.5） |
| `Visible` / `Enable` | 都是 `True`：顯示、可修改（見 4.6） |

**自動推斷 `Type` 的順序**（先中先贏）：

1. 註解裡有候選清單 → `Enum`
2. 值是 `true` / `false` / `yes` / `no`（不分大小寫）→ `Bool`
3. 值可以當整數讀 → `Int`
4. 值可以當小數讀 → `Double`
5. 其餘 → `Text`

⚠️ 兩個容易踩到的點：

- **`0` 和 `1` 不算 `Bool`**，會被推成 `Int`。想要開關語意就明寫 `; Type: Bool`。
- **整數值不會被推成 `Double`**。`3` 會是 `Int`；要當小數用就明寫 `; Type: Double`，
  或把值寫成 `3.0`。

> 小數位數是看**值的字面值**決定的：`3.14` → 2 位，`3` → 1 位，最多 6 位。
> 需要更多位數就把值寫得更精確，例如 `0.000`。

---

## 6. 沒有結構的註解

如果一段 key 註解的第一行非空白內容不是 `Name:`，它就會被整段當成**說明文字**，
只有一個額外規則：文字裡如果出現 `{a|b|c}`（大括號內至少有一個 `|`），
那組值會被抽出來當候選清單，並從說明文字中移除。

```ini
; 連線型態 { mock | real |sim } 預設 mock
type=mock
```

等同於：說明文字是「連線型態 預設 mock」，候選值是 `mock` / `real` / `sim`。

這種寫法可用，但資訊量少——沒有顯示名稱、沒有型別、沒有範圍、候選值沒有逐項說明，
全部只能靠猜。**新寫的註解請一律用結構化格式。**

---

## 7. 常見錯誤對照

| 寫法 | 問題 |
|---|---|
| `# Name: X` | `#` 不是註解符號，整行不會被當成註解 |
| 第一行寫 `; Description: ...`，`Name` 放後面 | 沒有從 `Name:` 起頭 → 整段退回無結構，`Type`／`Min`／`Max` 全部失效 |
| `; Type: Integer`、`; Type: String` | 不是五個合法型別之一 → 等同沒寫 |
| `; Min: 1,000` | 有千分位逗號 → 讀不出來 → 等同沒寫 |
| `; Max: inf`、`; Max: INF` | 無界字樣大小寫不對 → 讀不出來 → 等同沒寫（要寫 `Inf`） |
| `; Max: 十` | 不是數字 → 等同沒寫 |
| `Description` 續行寫 `Min: ...` | 被誤判成 `Min` 區塊 |
| `Type: Text` 卻寫了 `Min` / `Max` | 沒有意義，不會生效 |
| `Type: Enum` 卻沒寫 `Option` | 沒有候選值可選 |
| `; Enabled: False` | 關鍵字是 `Enable`，多一個 `d` 認不得 → 整行變成上一個區塊的續行 |
| `; Visible: True` | 不算錯，但預設就是 `True`，寫了是雜訊 |
| 註解和 key 之間插入別的 key | 註解會跟到錯的 key 上 |
| 註解寫在檔案最後、下面沒有 key | 不屬於任何 key，會被丟掉 |

---

## 8. 完整範例

```ini
; 產線通用設定
; 修改前請先通知 IT
[General]

; Name: Last Mac Address
; Description:
;   最後一次連線的裝置 MAC
;   由程式自動更新，不需手動填
; Type: Text
lastMacAddress=C0:18:50:91:34:73

; Name: Recent Version
; Type: Text
recentVersion=1.0.0.911

; Name: Connection Type
; Description:
;   連線型態
; Type: Enum
; Option:{mock|real|sim}
;   mock: 模擬資料
;   real: 連接實機
;   sim: 模擬器
type=mock

; Name: Host Call Log Level
; Description:
;   0 = 關閉，數字越大越詳細
; Type: Int
; Min: 0
; Max: 5
hostCallLogLevel=0

; Name: PA Minimum Voltage
; Description:
;   PA 最小電壓量測下限
; Type: Double
; Min: 0
; Max: 5
Voltage_PA_min=3.14

; Name: Enable Trace
; Description:
;   是否輸出追蹤訊息
; Type: Bool
enableTrace=false

; Name: Retry Count
; Description:
;   重試次數，沒有上限
; Type: Int
; Min: 0
retryCount=3

; Name: Device Serial
; Description:
;   出廠序號，只供顯示，不給改
; Type: Text
; Enable: False
deviceSerial=SN-000123

; Name: Debug Port
; Description:
;   除錯用連接埠，平常不顯示
; Type: Int
; Min: 1
; Max: 65535
; Visible: False
debugPort=5000
```

---

## 9. 快速檢查清單

寫完一段 key 註解，對照這幾點：

- [ ] 每一行都以 `;` 開頭
- [ ] 註解就貼在對應 key 的上方
- [ ] 第一行是 `Name:`
- [ ] 區塊順序是 `Name` → `Description` → `Type` → `Option` → `Min` → `Max` → `Visible` → `Enable`
- [ ] `Type` 是 `Text` / `Int` / `Double` / `Bool` / `Enum` 其中之一
- [ ] `Type: Enum` 有配 `Option:{...}`；其他型別沒有多寫 `Option`
- [ ] `Min` / `Max` 只出現在 `Int` / `Double`，而且真的有限制才寫
- [ ] `Visible` / `Enable` 只在要關掉時寫 `False`
- [ ] `Description` 的續行沒有以八個關鍵字加冒號開頭
