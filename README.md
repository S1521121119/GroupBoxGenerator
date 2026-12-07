# GroupBoxGenerator

把**帶結構化註解的 ini 檔**變成 **WinForms 設定畫面**：每個 `[Section]` 產生一個 GroupBox，
可以直接貼進 Visual Studio 設計工具，或匯出成可用的 UserControl、設定類別與 Binder（`.cs`）。

![主畫面](docs/images/main.png)

- 左側：ini 文字（可直接編輯），下方是 Log。
- 右側：每個 Section 一張即時預覽，附 Edit／Copy／Export／Delete。
- 輸出：**Copy** 到剪貼簿貼進 VS 設計工具，或 **Export** 成 4 個 `.cs` 檔。

---

## TL;DR

1. **執行程式**
   建置 `IniUiGenerator.sln` 後執行
   `IniUiGenerator.App\bin\Debug\net48\IniUiGenerator.App.exe`。

2. **開啟 ini**
   `File ▸ Open`（`Ctrl+O`）選一個 ini，第一次可以先用 [`docs/Sample.ini`](docs/Sample.ini)。
   開檔後會自動分析，右側出現每個 Section 的預覽，Namespace 自動帶入檔名。

3. **檢查預覽，需要就修改**
   - 直接改左側 ini 文字 → 按 `F5`（Analysis）重新產生預覽。
   - 或按預覽旁的 **Edit**，用表單改顯示名稱、型別、範圍等，按 OK 後會同步寫回左側 ini。

4. **輸出**
   - **Copy**：把這個 GroupBox 放上剪貼簿 → 到 VS 的 Form 設計畫面按 `Ctrl+V`。
   - **Export**：選資料夾 → 產生 4 個 `.cs` 檔（見[輸出](#輸出)）。
   - 多個 Section 一次處理：右上角的 **Copy All**／**Export All**。

5. **在專案中使用匯出的檔案**
   把 4 個 `.cs` 加進 WinForms 專案、建置一次，工具箱就會出現 `XxxControl`，拖到表單上即可。
   要讀寫值時用 Binder：

   ```csharp
   var binder = new SerialPortBinder(serialPortControl1);
   var setting = binder.Setting;   // 取得畫面目前的值
   setting.BaudRate = 115200;
   binder.Setting = setting;       // 整份套回畫面
   ```

> 手上的 ini 還沒有結構化註解？開檔後按 `F6`（Update），工具會把整份 ini 改寫成標準註解格式，
> 型別依值推斷，再依需要微調即可。記得 `Ctrl+S` 存檔。

---

## ini 結構

一個 `[Section]` 就是一個 GroupBox，Section 底下每個 key 就是一列欄位。
key 上方的註解決定這一列**長什麼樣子**：

```ini
; Serial port settings.          ← Section 說明：寫在 [ ] 上方，純文字
[Serial Port]

; Name: Baud Rate                ← 畫面上的標籤（必寫，且必須是第一行）
; Description:                   ← 說明（可多行，續行縮排三格）
;   Serial baud rate.
; Type: Int                      ← 型別，決定控制項
; Min: 1200                      ← 數值下限（Int／Double）
; Max: 115200                    ← 數值上限（Int／Double）
baudRate=9600                    ← 目前的值

; Name: Stop Bits
; Type: Enum
; Option: {None|One|Two}         ← 候選值（Enum／Bool 必寫）
;   None : No stop bit.
;   One  : (*)One stop bit.      ← (*) 標示預設值
;   Two  : Two stop bits.
stopBits=One
```

### 五種型別

| `Type` | 畫面控制項 | 值的範例 | 搭配的區塊 |
|---|---|---|---|
| `Text` | TextBox | `COM3` | — |
| `Int` | NumericUpDown | `9600` | `Min`／`Max`（選填） |
| `Double` | NumericUpDown（含小數） | `2.5` | `Min`／`Max`（選填） |
| `Bool` | CheckBox | `true`／`false` | `Option: {true\|false}` |
| `Enum` | ComboBox（下拉選單） | `One` | `Option: {a\|b\|c}` |

### 區塊順序

`Name` → `Description` → `Type` → `Option` → `Min` → `Max` → `Visible` → `ReadOnly`，用不到的區塊直接省略。

- `; Visible: False`：不顯示這一列（例：Sample 裡的 `deviceId`，所以預覽上看不到它）。
- `; ReadOnly: True`：看得到但不能改（例：Sample 裡的 `Read Timeout` 是灰色的）。

### 注意事項

- 註解只認 `;`，`#` **不是**註解。
- 第一行不是 `Name:` 時，整段註解會被當成一般說明，型別改由值推斷。
- 註解與值請用**英文**，避免其他程式讀寫時出現亂碼。
- 值超出 `Min`／`Max`，或 Enum 的值不在 `Option` 內時，預覽會顯示紅字「無法產生預覽」，原因寫在左下角 Log。

完整規則（續行縮排、Bool 寫法、常見錯誤）見 [`docs/IniComment.md`](docs/IniComment.md)。

---

## 介面與快捷鍵

| 選單 | 項目 | 快捷鍵 | 說明 |
|---|---|---|---|
| File | New | `Ctrl+N` | 清空 ini 文字與預覽 |
| File | Open | `Ctrl+O` | 開啟 ini，並自動分析 |
| File | Save／Save as | `Ctrl+S`／`Ctrl+Shift+S` | 儲存 ini（UTF-8 含 BOM、CRLF） |
| Tools | Analysis | `F5` | 依左側 ini 文字重新產生所有預覽 |
| Tools | Update | `F6` | 把左側 ini 整份改寫成結構化註解格式 |
| View | Dock Panel／Float Panel | — | 右側面板停駐、浮動或隱藏 |
| View | Panel Position | — | 右側面板放在右邊或下方 |

每張預覽旁的按鈕：

| 按鈕 | 作用 |
|---|---|
| **Delete** | 從 ini 文字中刪除這個 Section（會先確認） |
| **Edit** | 開啟 Section Setting 編輯視窗，按 OK 後寫回 ini 文字 |
| **Copy** | 把 GroupBox 放上剪貼簿，貼進 VS 設計工具 |
| **Export** | 匯出這個 Section 的 4 個 `.cs` 檔 |

### Edit：用表單調整欄位

![Section Setting](docs/images/edit.png)

- 上方：`Namespace`、`BaseName`（產生的類別名稱前綴）、Section 說明。
- 左側選 key，右側改 `Name`、`Type`、`Min`／`Max`、`Options`、目前值（`Content`）、說明、`Visible`、`ReadOnly`。
- 按 **OK** 時會檢查內容，有錯會列出原因，不會關閉視窗。

---

## 輸出

### Copy：貼進 VS 設計工具

只複製**畫面**（GroupBox 與裡面的 Label、輸入控制項），適合想自己接程式邏輯的情況。
到 VS 開啟 Form 的設計畫面，按 `Ctrl+V` 即可。

### Export：產生完整的 `.cs` 檔

以 `[Serial Port]`（BaseName 為 `SerialPort`）為例，每個 Section 會產生 4 個檔案：

| 檔案 | 內容 |
|---|---|
| `SerialPortControl.cs` | UserControl：每個欄位一個屬性與一個 `ValueChanged` 事件 |
| `SerialPortControl.Designer.cs` | 版面配置（`InitializeComponent`） |
| `SerialPort.cs` | 設定類別（POCO），以及 Enum 欄位的列舉型別 |
| `SerialPortBinder.cs` | 讓設定類別與畫面保持同步 |

輸出位置：

- **Export**（單一 Section）：`<選擇的資料夾>\<BaseName>\`
- **Export All**：`<選擇的資料夾>\<Namespace>\<BaseName>\`

```
Sample\                          ← Namespace（Export All 才有這層）
├─ SerialPort\
│  ├─ SerialPortControl.cs
│  ├─ SerialPortControl.Designer.cs
│  ├─ SerialPort.cs
│  └─ SerialPortBinder.cs
└─ Trace\
   └─ ...
```

已存在的檔案會先詢問是否覆寫。

---

## 命令列版本

同一套產生邏輯也有命令列工具 `IniUiGenerator.Cli.exe`，適合批次處理或放進建置流程：

```bat
IniUiGenerator.Cli.exe Sample.ini out\          :: 產生 .cs
IniUiGenerator.Cli.exe -r old.ini new.ini       :: 只把 ini 改寫成結構化註解
```

所有參數見 [`IniUiGenerator.Cli/docs/IniUiGenerator.Cli.Usage.txt`](IniUiGenerator.Cli/docs/IniUiGenerator.Cli.Usage.txt)。

---

## 建置需求

- Windows、.NET Framework 4.8
- Visual Studio 2022（或支援 SDK 樣式 `net48` 專案的 MSBuild）
- 開啟 `IniUiGenerator.sln` 建置即可；NuGet 套件會自動還原。

| 專案 | 用途 |
|---|---|
| `IniUiGenerator.App` | 圖形介面主程式（單一 exe） |
| `IniUiGenerator.Cli` | 命令列工具 |
| `IniUiGenerator.UI` | 介面元件 |
| `IniUiGenerator.Core` | ini 解析與程式碼產生 |
