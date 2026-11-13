# WinForms 設定 GroupBox 繪製規範（Step by Step）

> 本文件是自足的規格：**不需要任何原始碼或執行檔**，照著步驟就能手寫（或由 LLM 產出）
> 與既有產品風格一致的 WinForms 設定面板。
> 適用環境：.NET Framework 4.x WinForms、C# 7.3 以上、系統預設字型（`AutoScaleDimensions = 6F, 12F`）。

---

## 0. 成品長什麼樣子

一個「設定區段」（例如 ini 的一個 `[Section]`）產出一個 **UserControl**，裡面只放一個 **GroupBox**。
GroupBox 內每個設定值占一列：**左邊右對齊的 Label + 右邊固定寬度的輸入控制項**。

```
+General----------------------+
|    Last Mac Address [C0:18:5]|
|                Type [mock  v]|
| Host Call Log Level [  0  ^v]|
|  PA Minimum Voltage [3.14 ^v]|
|        Enable Trace [ ]      |
+-----------------------------+
```

每個區段產出 **3 個檔案**：

| 檔案 | 內容 |
|---|---|
| `{Base}SettingControl.cs` | `UserControl` 本體，每個欄位一組執行緒安全的 `Update…Value` / `Get…Value` 方法 |
| `{Base}SettingControl.Designer.cs` | `InitializeComponent()`，所有座標都是**寫死的整數** |
| `{Base}Presenter.cs` | 各 enum 型別、POCO（`{Base}Setting`）、Presenter（`Pull` / `Push`） |

---

## Step 1：整理欄位清單

對每個設定值決定以下資訊（順序即畫面由上而下的列順序）：

| 項目 | 說明 | 例 |
|---|---|---|
| KeyName | 原始 key | `lastMacAddress` |
| Kind | `Text` / `Int` / `Double` / `Bool` / `Enum` 其一 | `Text` |
| LabelText | 顯示文字（見 Step 2） | `Last Mac Address` |
| Content | 預設值（字串） | `C0:18:50:91:34:73` |
| Min / Max | 僅 Int / Double；可為「無界」 | `0` / `5` |
| DecimalPlaces | 僅 Double | `2` |
| Options | 僅 Enum：候選值清單 | `mock, real, sim` |
| Description | 說明文字（可空） | `上次連線的網卡位址` |
| Visible | 是否顯示，預設 `true` | |
| Enabled | 是否可修改，預設 `true` | |

### 型別判斷順序

**Enum → Bool → Int → Double → Text**（先符合者勝出）。

| Kind | 控制項 | 前綴 | CLR 型別 |
|---|---|---|---|
| Text | `TextBox` | `txt` | `string` |
| Int | `NumericUpDown` | `nud` | `int` |
| Double | `NumericUpDown`（帶小數位） | `nud` | `double` |
| Bool | `CheckBox`（不帶文字） | `chk` | `bool` |
| Enum | `ComboBox`（`DropDownList`） | `cmb` | 產生的 enum 型別 |

---

## Step 2：命名

### 2.1 切詞規則

1. 所有非英數字元（`_`、`-`、空白…）視為分隔。
2. 小寫或數字後面接大寫時斷開（`lastMac` → `last Mac`）。
3. 字母後面接數字時斷開（`port2` → `port 2`）。
4. 每個詞**只把首字母轉大寫**，其餘字元保持原樣（`PA` 仍為 `PA`）。

### 2.2 各種名稱

| 角色 | 公式 | 例（Section=`General`, Key=`lastMacAddress`） |
|---|---|---|
| Identifier | 詞直接相接（PascalCase）；若以數字開頭則前面補 `_` | `LastMacAddress` |
| LabelText | 詞以空白相接；若有人工指定的顯示名稱則優先使用 | `Last Mac Address` |
| Label 欄位名 | `lbl` + Identifier | `lblLastMacAddress` |
| 控制項欄位名 | 型別前綴 + Identifier | `txtLastMacAddress` |
| POCO 屬性名 | Identifier | `LastMacAddress` |
| 方法名 | `Update{Identifier}Value` / `Get{Identifier}Value` | `UpdateLastMacAddressValue` |
| GroupBox 欄位名 | `gbx` + PascalCase(Section) | `gbxGeneral` |
| GroupBox.Text | Section 原名 | `General` |
| UserControl 類別 | `{Base}SettingControl` | `GeneralSettingControl` |
| POCO 類別 | `{Base}Setting` | `GeneralSetting` |
| Presenter 類別 | `{Base}Presenter` | `GeneralPresenter` |
| enum 型別 | `{Base}{Identifier}` | `GeneralType`（Key=`type`） |
| enum 成員 | 候選值做 Identifier 轉換 | `mock` → `Mock` |

`{Base}` 預設 = PascalCase(Section)。
私有欄位一律 `_camelCase`（`_presenter`、`_view`、`_setting`）。
**不使用** `label1`、`textBox1`、`groupBox1` 這類預設名。

---

## Step 3：排版常數

| 常數 | 值 | 意義 |
|---|---|---|
| `Pad` | **10** | GroupBox 外框到內容的距離（左、右、下三邊） |
| `LabelGap` | **10** | Label 右緣到輸入控制項左緣的間隙 |
| `CtrlWidth` | **160** | 所有輸入控制項的固定寬度 |
| `LabelHeight` | **26** | Label 固定高度 |
| `RowMargin` | **6** | 上一列控制項底端到下一列控制項頂端的空隙 |
| `TopMargin` | **3** | 內容區頂端到第一列控制項的距離（上緣**不用** 10，因為標題帶已經佔了空間） |
| `LabelSlack` | **8** | 量測 Label 文字寬度後額外加的餘裕，避免長標籤折行 |
| `ContentTop` | **15**（預設字型） | GroupBox 標題帶高度 = `new GroupBox { Padding = Padding.Empty }.DisplayRectangle.Top` |

### 控制項自然高度（預設字型）

TextBox / ComboBox / NumericUpDown 會依字型自行決定高度，**指定的 Height 會被忽略**，所以必須用實際值：

| Kind | 控制項 | 高度 |
|---|---|---|
| Text | TextBox | **22** |
| Int / Double | NumericUpDown | **22** |
| Enum | ComboBox | **20** |
| Bool | CheckBox（`AutoSize = false`） | **24** |

> 若字型不是系統預設，請以 `new TextBox { Font = f }.Height` 這類方式實測後代入，不要沿用上表。

---

## Step 4：計算座標（全部用整數運算）

```
LabelWidth = max( TextRenderer.MeasureText(LabelText, Font).Width ，只算 Visible 的列 ) + LabelSlack
CtrlLeft   = Pad + LabelWidth + LabelGap

ctrlTop        = ContentTop + TopMargin        // 預設字型 = 18
lastCtrlBottom = ctrlTop

對每一列 i（依序）：
    h = 該列控制項自然高度
    Control.Bounds = (CtrlLeft, ctrlTop, CtrlWidth, h)
    Label.Bounds   = (Pad, ctrlTop + h/2 - LabelHeight/2, LabelWidth, LabelHeight)   // h/2 與 26/2 都是整數除法
    若 Visible：
        lastCtrlBottom = ctrlTop + h
        ctrlTop        = lastCtrlBottom + RowMargin
    否則（隱藏列）：
        座標照填（取「下一個可見列會放的位置」），但 ctrlTop 不往下推 → 不佔位

GroupBox.Width  = CtrlLeft + CtrlWidth + Pad
GroupBox.Height = lastCtrlBottom + Pad
UserControl.Size = GroupBox.Size
```

Label 的 Y 位移速查（讓 Label 與控制項共用水平中線）：

| 控制項高度 | Label.Y |
|---|---|
| 22 | ctrlTop − 2 |
| 20 | ctrlTop − 3 |
| 24 | ctrlTop − 1 |

### 計算範例

Section=`General`，5 個欄位，假設量得 `LabelWidth = 107`（最長為 `Host Call Log Level`）：

`CtrlLeft = 10 + 107 + 10 = 127`

| # | Key | Kind | h | Control (X,Y,W,H) | Label (X,Y,W,H) |
|---|---|---|---|---|---|
| 0 | lastMacAddress | Text | 22 | 127, 18, 160, 22 | 10, 16, 107, 26 |
| 1 | type | Enum | 20 | 127, 46, 160, 20 | 10, 43, 107, 26 |
| 2 | hostCallLogLevel | Int | 22 | 127, 72, 160, 22 | 10, 70, 107, 26 |
| 3 | Voltage_PA_min | Double | 22 | 127, 100, 160, 22 | 10, 98, 107, 26 |
| 4 | enableTrace | Bool | 24 | 127, 128, 160, 24 | 10, 127, 107, 26 |

`lastCtrlBottom = 128 + 24 = 152` → GroupBox = **297 × 162**（`127 + 160 + 10`，`152 + 10`）。

---

## Step 5：各控制項屬性

### 共通

| 對象 | 屬性 |
|---|---|
| GroupBox | `Location = (0,0)`、`Padding = new Padding(0)`、`Dock = DockStyle.Fill`、`Size` = 計算值、`TabIndex = 0`、`TabStop = false` |
| Label | `AutoSize = false`（Designer 中 Label 預設即為 false，不必另寫）、`TextAlign = ContentAlignment.MiddleRight`、**不設 Anchor** |
| 輸入控制項 | `Anchor = Top \| Left \| Right`（隨 GroupBox 變寬） |
| UserControl | `AutoScaleDimensions = new SizeF(6F, 12F)`、`AutoScaleMode = AutoScaleMode.Font`、`Size` = GroupBox 尺寸 |

`Visible = false` 時 Label 與控制項**兩者**都輸出 `Visible = false`；`Enabled = false` 只套在**輸入控制項**（Label 維持可用）。
兩者都只在為 `false` 時才寫出來；隱藏或停用的欄位仍然產生控制項、方法與 POCO 屬性。

### 依型別

| Kind | 額外屬性 |
|---|---|
| Text | `Text = Content` |
| Enum | `DropDownStyle = DropDownList`、`FormattingEnabled = true`、`Items.AddRange(new object[] { {EnumType}.{Member}, … })`（**放 enum 值而不是字串**）、`SelectedIndex` = Content 在候選清單中的索引（找不到為 0） |
| Bool | `AutoSize = false`（必要，否則高度會被自動縮放蓋掉）、`Checked` / `CheckState` 依 Content、`Text = ""`（文字由左邊 Label 負責）、`UseVisualStyleBackColor = true` |
| Int | `Minimum` / `Maximum` / `Value` |
| Double | 另加 `DecimalPlaces` 與 `Increment = 10^-DecimalPlaces`（2 位 → `0.01`） |

### NumericUpDown 範圍規則

- 無界下限/上限：Int 用 `int.MinValue` / `int.MaxValue`；Double 用 **±1,000,000,000,000,000（1e15）**。
  **不要用 `decimal.MinValue/MaxValue`**，按上下鍵時會溢位。
- `Value` 必須夾在 `[Minimum, Maximum]` 之間；`Minimum`、`Maximum` 要比 `Value` 先設定。
- `DecimalPlaces` 限 `0～15`；Double 的小數位數由預設值推得（`3.14` → 2，沒有小數點 → 1）。
- 數值的 Designer 寫法用 `new decimal(new int[] { lo, mid, hi, flags })`（即 `decimal.GetBits`）：

| 值 | 寫法 |
|---|---|
| 0 | `new decimal(new int[] {0, 0, 0, 0})` |
| 5 | `new decimal(new int[] {5, 0, 0, 0})` |
| 0.01 | `new decimal(new int[] {1, 0, 0, 131072})` |
| 3.14 | `new decimal(new int[] {314, 0, 0, 131072})` |
| int.MaxValue | `new decimal(new int[] {2147483647, 0, 0, 0})` |
| int.MinValue | `new decimal(new int[] {-2147483648, 0, 0, -2147483648})` |
| 1e15 | `new decimal(new int[] {-1530494976, 232830, 0, 0})` |
| -1e15 | `new decimal(new int[] {-1530494976, 232830, 0, -2147483648})` |

### TabIndex

GroupBox 內從 0 起算，**依列順序 Label、控制項交替遞增**：第 i 列 Label = `2i`、控制項 = `2i+1`。

---

## Step 6：寫 `{Base}SettingControl.Designer.cs`

順序固定：
1. 建立 GroupBox，再依列順序建立每列的 Label 與控制項。
2. `gbx….SuspendLayout()` → 每個 NumericUpDown `BeginInit()` → `this.SuspendLayout()`。
3. GroupBox 區段：依列順序 `Controls.Add(label)`、`Controls.Add(control)`，再寫 GroupBox 屬性。
4. 每列 Label 區段、控制項區段（屬性順序照下方範例；`Anchor` 一律放在控制項區段最前面）。
5. UserControl 區段 → `gbx….ResumeLayout(false)` → `gbx….PerformLayout()` → 每個 NumericUpDown `EndInit()` → `this.ResumeLayout(false)`。
6. 欄位宣告全部 `private`，**不改 internal**。

範例（Step 4 的 5 個欄位，namespace `CustomSetting`）：

```csharp
namespace CustomSetting
{
    partial class GeneralSettingControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbxGeneral = new System.Windows.Forms.GroupBox();
            this.lblLastMacAddress = new System.Windows.Forms.Label();
            this.txtLastMacAddress = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblHostCallLogLevel = new System.Windows.Forms.Label();
            this.nudHostCallLogLevel = new System.Windows.Forms.NumericUpDown();
            this.lblVoltagePAMin = new System.Windows.Forms.Label();
            this.nudVoltagePAMin = new System.Windows.Forms.NumericUpDown();
            this.lblEnableTrace = new System.Windows.Forms.Label();
            this.chkEnableTrace = new System.Windows.Forms.CheckBox();
            this.gbxGeneral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHostCallLogLevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVoltagePAMin)).BeginInit();
            this.SuspendLayout();
            // 
            // gbxGeneral
            // 
            this.gbxGeneral.Controls.Add(this.lblLastMacAddress);
            this.gbxGeneral.Controls.Add(this.txtLastMacAddress);
            this.gbxGeneral.Controls.Add(this.lblType);
            this.gbxGeneral.Controls.Add(this.cmbType);
            this.gbxGeneral.Controls.Add(this.lblHostCallLogLevel);
            this.gbxGeneral.Controls.Add(this.nudHostCallLogLevel);
            this.gbxGeneral.Controls.Add(this.lblVoltagePAMin);
            this.gbxGeneral.Controls.Add(this.nudVoltagePAMin);
            this.gbxGeneral.Controls.Add(this.lblEnableTrace);
            this.gbxGeneral.Controls.Add(this.chkEnableTrace);
            this.gbxGeneral.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxGeneral.Location = new System.Drawing.Point(0, 0);
            this.gbxGeneral.Padding = new System.Windows.Forms.Padding(0);
            this.gbxGeneral.Name = "gbxGeneral";
            this.gbxGeneral.Size = new System.Drawing.Size(297, 162);
            this.gbxGeneral.TabIndex = 0;
            this.gbxGeneral.TabStop = false;
            this.gbxGeneral.Text = "General";
            // 
            // lblLastMacAddress
            // 
            this.lblLastMacAddress.Location = new System.Drawing.Point(10, 16);
            this.lblLastMacAddress.Name = "lblLastMacAddress";
            this.lblLastMacAddress.Size = new System.Drawing.Size(107, 26);
            this.lblLastMacAddress.TabIndex = 0;
            this.lblLastMacAddress.Text = "Last Mac Address";
            this.lblLastMacAddress.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLastMacAddress
            // 
            this.txtLastMacAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLastMacAddress.Location = new System.Drawing.Point(127, 18);
            this.txtLastMacAddress.Name = "txtLastMacAddress";
            this.txtLastMacAddress.Size = new System.Drawing.Size(160, 22);
            this.txtLastMacAddress.TabIndex = 1;
            this.txtLastMacAddress.Text = "C0:18:50:91:34:73";
            // 
            // lblType
            // 
            this.lblType.Location = new System.Drawing.Point(10, 43);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(107, 26);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type";
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbType
            // 
            this.cmbType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Items.AddRange(new object[] {
            GeneralType.Mock,
            GeneralType.Real,
            GeneralType.Sim});
            this.cmbType.Location = new System.Drawing.Point(127, 46);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(160, 20);
            this.cmbType.TabIndex = 3;
            this.cmbType.SelectedIndex = 0;
            // 
            // lblHostCallLogLevel
            // 
            this.lblHostCallLogLevel.Location = new System.Drawing.Point(10, 70);
            this.lblHostCallLogLevel.Name = "lblHostCallLogLevel";
            this.lblHostCallLogLevel.Size = new System.Drawing.Size(107, 26);
            this.lblHostCallLogLevel.TabIndex = 4;
            this.lblHostCallLogLevel.Text = "Host Call Log Level";
            this.lblHostCallLogLevel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudHostCallLogLevel
            // 
            this.nudHostCallLogLevel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudHostCallLogLevel.Location = new System.Drawing.Point(127, 72);
            this.nudHostCallLogLevel.Maximum = new decimal(new int[] {2147483647, 0, 0, 0});
            this.nudHostCallLogLevel.Minimum = new decimal(new int[] {-2147483648, 0, 0, -2147483648});
            this.nudHostCallLogLevel.Name = "nudHostCallLogLevel";
            this.nudHostCallLogLevel.Size = new System.Drawing.Size(160, 22);
            this.nudHostCallLogLevel.TabIndex = 5;
            this.nudHostCallLogLevel.Value = new decimal(new int[] {0, 0, 0, 0});
            // 
            // lblVoltagePAMin
            // 
            this.lblVoltagePAMin.Location = new System.Drawing.Point(10, 98);
            this.lblVoltagePAMin.Name = "lblVoltagePAMin";
            this.lblVoltagePAMin.Size = new System.Drawing.Size(107, 26);
            this.lblVoltagePAMin.TabIndex = 6;
            this.lblVoltagePAMin.Text = "PA Minimum Voltage";
            this.lblVoltagePAMin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudVoltagePAMin
            // 
            this.nudVoltagePAMin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nudVoltagePAMin.Location = new System.Drawing.Point(127, 100);
            this.nudVoltagePAMin.DecimalPlaces = 2;
            this.nudVoltagePAMin.Increment = new decimal(new int[] {1, 0, 0, 131072});
            this.nudVoltagePAMin.Maximum = new decimal(new int[] {5, 0, 0, 0});
            this.nudVoltagePAMin.Minimum = new decimal(new int[] {0, 0, 0, 0});
            this.nudVoltagePAMin.Name = "nudVoltagePAMin";
            this.nudVoltagePAMin.Size = new System.Drawing.Size(160, 22);
            this.nudVoltagePAMin.TabIndex = 7;
            this.nudVoltagePAMin.Value = new decimal(new int[] {314, 0, 0, 131072});
            // 
            // lblEnableTrace
            // 
            this.lblEnableTrace.Location = new System.Drawing.Point(10, 127);
            this.lblEnableTrace.Name = "lblEnableTrace";
            this.lblEnableTrace.Size = new System.Drawing.Size(107, 26);
            this.lblEnableTrace.TabIndex = 8;
            this.lblEnableTrace.Text = "Enable Trace";
            this.lblEnableTrace.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // chkEnableTrace
            // 
            this.chkEnableTrace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chkEnableTrace.AutoSize = false;
            this.chkEnableTrace.Checked = false;
            this.chkEnableTrace.CheckState = System.Windows.Forms.CheckState.Unchecked;
            this.chkEnableTrace.Location = new System.Drawing.Point(127, 128);
            this.chkEnableTrace.Name = "chkEnableTrace";
            this.chkEnableTrace.Size = new System.Drawing.Size(160, 24);
            this.chkEnableTrace.TabIndex = 9;
            this.chkEnableTrace.Text = "";
            this.chkEnableTrace.UseVisualStyleBackColor = true;
            // 
            // GeneralSettingControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbxGeneral);
            this.Name = "GeneralSettingControl";
            this.Size = new System.Drawing.Size(297, 162);
            this.gbxGeneral.ResumeLayout(false);
            this.gbxGeneral.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudHostCallLogLevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVoltagePAMin)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox gbxGeneral;
        private System.Windows.Forms.Label lblLastMacAddress;
        private System.Windows.Forms.TextBox txtLastMacAddress;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblHostCallLogLevel;
        private System.Windows.Forms.NumericUpDown nudHostCallLogLevel;
        private System.Windows.Forms.Label lblVoltagePAMin;
        private System.Windows.Forms.NumericUpDown nudVoltagePAMin;
        private System.Windows.Forms.Label lblEnableTrace;
        private System.Windows.Forms.CheckBox chkEnableTrace;
    }
}
```

> 若某列 `Visible = false`，在該 Label 與控制項區段最後各加 `.Visible = false;`；
> 若 `Enabled = false`，在控制項區段 `Location` 之前加 `.Enabled = false;`。

---

## Step 7：寫 `{Base}SettingControl.cs`

規則：
- **不產生強型別 property**，對外只有逐欄位的 `Update…Value` / `Get…Value` 方法，加上公開的 `Presenter`。
- 每個方法都用 `InvokeRequired` + `Invoke(new Action(...))` **遞迴自呼叫**的固定結構。
- Get 方法一律用區域變數 `result` 捱回，**不用 `Func<T>`**。

| Kind | Update 內的賦值 | Get 內的讀值 |
|---|---|---|
| Text | `txtX.Text = value` | `txtX.Text` |
| Int | `nudX.Value = value` | `(int)nudX.Value` |
| Double | `nudX.Value = (decimal)value` | `(double)nudX.Value` |
| Bool | `chkX.Checked = value` | `chkX.Checked` |
| Enum | `cmbX.SelectedItem = value` | `(EnumType)cmbX.SelectedItem` |

```csharp
using System;
using System.Windows.Forms;

namespace CustomSetting
{
    /// <summary>
    /// General 設定的輸入介面。
    /// </summary>
    public partial class GeneralSettingControl : UserControl
    {
        private readonly GeneralPresenter _presenter;

        /// <summary>
        /// 這個控制項專屬的 Presenter，供宿主整組存取設定值。
        /// </summary>
        public GeneralPresenter Presenter => _presenter;

        /// <summary>
        /// 建立控制項並掛上 Presenter。
        /// </summary>
        public GeneralSettingControl()
        {
            InitializeComponent();
            _presenter = new GeneralPresenter(this);
        }

        /// <summary>
        /// 寫入 type 的值。可從任意執行緒呼叫。
        /// </summary>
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

        /// <summary>
        /// 讀出 type 目前的值。可從任意執行緒呼叫。
        /// </summary>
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

        // …其餘欄位依同一結構，每個欄位一組 Update / Get，順序同列順序…
    }
}
```

---

## Step 8：寫 `{Base}Presenter.cs`

同一檔依序放：**各 enum 型別 → POCO → Presenter**。

```csharp
namespace CustomSetting
{
    /// <summary>
    /// type 的候選值。
    /// </summary>
    public enum GeneralType
    {
        /// <summary>ini 值 mock。</summary>
        Mock,

        /// <summary>ini 值 real。</summary>
        Real,

        /// <summary>ini 值 sim。</summary>
        Sim
    }

    /// <summary>
    /// General 的設定值。
    /// </summary>
    public class GeneralSetting
    {
        /// <summary>上次連線的網卡位址</summary>
        public string LastMacAddress { get; set; }

        /// <summary>連線型態 預設 mock</summary>
        public GeneralType Type { get; set; }

        // …每個欄位一個屬性；summary 取 Description 第一行，空白時改用 KeyName…
    }

    /// <summary>
    /// 在 GeneralSettingControl 與 GeneralSetting 之間搬值。
    /// </summary>
    public class GeneralPresenter
    {
        private readonly GeneralSettingControl _view;
        private GeneralSetting _setting = new GeneralSetting();

        /// <summary>
        /// 目前持有的設定值。
        /// </summary>
        public GeneralSetting Setting
        {
            get => _setting;
            set => _setting = value;
        }

        /// <summary>
        /// 綁定到指定的控制項。
        /// </summary>
        public GeneralPresenter(GeneralSettingControl view)
        {
            _view = view;
        }

        /// <summary>
        /// 把畫面上的值收進 <see cref="Setting"/>。
        /// </summary>
        public void Pull()
        {
            _setting.LastMacAddress = _view.GetLastMacAddressValue();
            _setting.Type = _view.GetTypeValue();
            // …
        }

        /// <summary>
        /// 把 <see cref="Setting"/> 的值寫回畫面。
        /// </summary>
        public void Push()
        {
            _view.UpdateLastMacAddressValue(_setting.LastMacAddress);
            _view.UpdateTypeValue(_setting.Type);
            // …
        }
    }
}
```

字串值轉 enum 時用 `Enum.Parse(typeof(T), s, ignoreCase: true)`。

宿主用法：

```csharp
ctrl.UpdateTypeValue(GeneralType.Real);   // 單一欄位
ctrl.Presenter.Pull();                    // 整組收值
var setting = ctrl.Presenter.Setting;
```

---

## Step 9（選用）：Label tooltip

若在執行期另外掛 tooltip，共用一個 `ToolTip` 元件，掛在 **Label** 上（不是輸入控制項，這樣停用的欄位也看得到）：

```
Key Name: {KeyName}
Description: {Description}
```

Description 為空時只留第一行。

---

## Step 10：自我檢查清單

- [ ] UserControl 只含一個 GroupBox；GroupBox `Location (0,0)`、`Padding 0`、`Dock Fill`、尺寸 = UserControl 尺寸。
- [ ] 所有 Label：X = 10、寬度一致（= LabelWidth）、高 26、`MiddleRight`、無 Anchor。
- [ ] 所有輸入控制項：X = CtrlLeft、寬 160、高為該型別自然高度、Anchor = `Top | Left | Right`。
- [ ] 第一列控制項 Y = ContentTop + 3（預設 18）；之後每列 Y = 上一列 Y + 上一列高度 + 6。
- [ ] Label 與同列控制項垂直置中（Label.Y = ctrlY + h/2 − 13）。
- [ ] GroupBox 寬 = CtrlLeft + 170；高 = 最後一個可見列底端 + 10。
- [ ] 隱藏列不佔位、也不計入 LabelWidth，但控制項與方法照樣存在。
- [ ] CheckBox `AutoSize = false`、`Text = ""`。
- [ ] ComboBox 為 `DropDownList`，`Items` 放的是 enum 值。
- [ ] NumericUpDown 無界不用 `decimal.MinValue/MaxValue`；`Value` 在範圍內；Double 有 `DecimalPlaces` 與對應 `Increment`。
- [ ] TabIndex 依列順序 Label、控制項交替遞增。
- [ ] 命名全部用前綴 + PascalCase，沒有 `label1` 之類的預設名；私有欄位 `_camelCase`。
- [ ] UI 讀寫一律經過 `Update…Value` / `Get…Value` 的 `InvokeRequired` 結構，Get 用區域變數捱回。
