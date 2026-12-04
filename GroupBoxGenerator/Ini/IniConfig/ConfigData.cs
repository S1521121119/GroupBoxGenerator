//=============================================================================================================================
//
//                                                  EDIT HISTORY FOR MODULE
//
//  This section contains comments describing changes made to the module.
//  Notice that changes are listed in chronological order.
//
//  when            ver             who                     what, where, why
//  ----------      ----------      ----------------        -------------------------------------------------------------------
//  2026-11-26      0.00.001        Jeff.WK.Lin             Create
//  2026-12-04      0.00.002        Jeff.WK.Lin             Add parse options, Clone and ConvertTo
//  2026-12-04      0.00.003        Jeff.WK.Lin             Allow Option block for Bool
//
//=============================================================================================================================

using System.Collections.Generic;

namespace AggregateUtilityCore.UtilityFiles.IniConfig
{
    /// <summary>
    /// 單一 ini Key 的型別化設定資料，所有 <c>ConfigXxx</c> 的共同基底。
    /// <para>
    /// 模型化 <c>docs/IniComment.md</c> 規範的八個區塊：<c>Name</c>、<c>Description</c>、<c>Type</c>、
    /// <c>Option</c>、<c>Min</c>、<c>Max</c>、<c>Visible</c>、<c>ReadOnly</c>。
    /// 規範外的寫法由 <see cref="Parse"/> 以警告回報，不會被悄悄吞掉。
    /// </para>
    /// <para>
    /// 雙向轉換：<see cref="Parse"/> 由「註解行 + 值字串」建立物件；<see cref="ToCommentLines"/> 與
    /// <see cref="ValueText"/> 再寫回去。
    /// </para>
    /// </summary>
    public abstract class ConfigData
    {
        /// <summary>
        /// 建立一個名稱與說明都是空字串的設定資料。
        /// </summary>
        protected ConfigData()
        {
            Section = string.Empty;
            Key = string.Empty;
            Name = string.Empty;
            Description = string.Empty;
            Visible = true;
            ReadOnly = false;
        }

        /// <summary>所屬 Section 名稱。</summary>
        public string Section { get; set; }

        /// <summary>ini 的 key 名稱。</summary>
        public string Key { get; set; }

        /// <summary>顯示名稱，對應 <c>; Name:</c>。空字串時輸出改用 <see cref="Key"/>。</summary>
        public string Name { get; set; }

        /// <summary>說明文字，對應 <c>; Description:</c>，可多行（以 CRLF 分隔）。</summary>
        public string Description { get; set; }

        /// <summary>是否呈現給使用者，對應 <c>; Visible:</c>。預設 <c>true</c>，只有 <c>false</c> 時才寫出。</summary>
        public bool Visible { get; set; }

        /// <summary>
        /// 是否唯讀（使用者看得到但改不了），對應 <c>; ReadOnly:</c>。預設 <c>false</c>，只有 <c>true</c> 時才寫出。
        /// </summary>
        public bool ReadOnly { get; set; }

        /// <summary>值的型別，對應 <c>; Type:</c>。</summary>
        public abstract ConfigKind Kind { get; }

        /// <summary>
        /// 寫進 ini 的值字串。值不合法時（見 <see cref="IsValueValid"/>）回傳當初讀到的原字串，避免匯出時資料遺失。
        /// </summary>
        public abstract string ValueText { get; }

        /// <summary>目前的值是否合法。<see cref="SetValueText"/> 解析失敗後為 <c>false</c>，直到設定了合法的值。</summary>
        public abstract bool IsValueValid { get; }

        /// <summary>
        /// 由字串設定值。解析失敗時不擲例外：保留原字串、<see cref="IsValueValid"/> 變成 <c>false</c>。
        /// </summary>
        /// <param name="text">ini 的值字串。</param>
        /// <returns>解析成功時為 <c>true</c>。</returns>
        public abstract bool SetValueText(string text);

        /// <summary>
        /// 把這個 Key 寫成結構化註解行，<b>不含</b> <c>;</c> 前綴（如 <c>" Name: X"</c>、<c>"   ..."</c>）。
        /// 區塊順序固定：Name → Description → Type → Option → Min → Max → Visible → ReadOnly。
        /// </summary>
        /// <returns>註解行，順序即輸出順序。</returns>
        public IList<string> ToCommentLines()
        {
            var lines = new List<string>
            {
                " Name: " + (string.IsNullOrEmpty(Name) ? Key : Name)
            };

            var description = ConfigCommentCodec.SplitLines(Description);
            if (description.Count > 0)
            {
                lines.Add(" Description:");
                foreach (var line in description) lines.Add("   " + line);
            }

            lines.Add(" Type: " + Kind);
            WriteTypeDetails(lines);

            if (!Visible) lines.Add(" Visible: False");
            if (ReadOnly) lines.Add(" ReadOnly: True");

            return lines;
        }

        /// <summary>
        /// 把 <see cref="ToCommentLines"/> 以 CRLF 串成一個字串，可直接交給 <c>IniFile.WriteKeyComment</c>。
        /// </summary>
        public string ToComment()
        {
            return string.Join("\r\n", ToCommentLines());
        }

        /// <summary>
        /// 檢查內容是否合法：值能否解析、是否在範圍或候選清單內等。
        /// </summary>
        /// <returns>錯誤訊息（含 <c>[Section] Key:</c> 前綴）；沒有錯誤時為空清單。</returns>
        public virtual IList<string> Validate()
        {
            var errors = new List<string>();
            if (string.IsNullOrWhiteSpace(Key)) errors.Add(Prefix + "key is empty");
            if (!IsValueValid) errors.Add(Prefix + string.Format("value '{0}' is not a valid {1}", ValueText, Kind));
            return errors;
        }

        /// <summary>
        /// 深拷貝。
        /// </summary>
        public virtual ConfigData Clone()
        {
            return (ConfigData)MemberwiseClone();
        }

        /// <summary>
        /// 建立指定型別的新物件，沿用 Section、Key、Name、Description、Visible、ReadOnly，
        /// 再以目前的 <see cref="ValueText"/> 設定值（解析失敗時保留原字串）。型別專屬欄位為預設值。
        /// </summary>
        /// <param name="kind">新的型別。</param>
        public ConfigData ConvertTo(ConfigKind kind)
        {
            var item = Create(kind);
            item.Section = Section;
            item.Key = Key;
            item.Name = Name;
            item.Description = Description;
            item.Visible = Visible;
            item.ReadOnly = ReadOnly;
            item.SetValueText(ValueText);
            return item;
        }

        /// <summary>除錯用：<c>[Section] Key = Value (Kind)</c>。</summary>
        public override string ToString()
        {
            return string.Format("[{0}] {1} = {2} ({3})", Section, Key, ValueText, Kind);
        }

        /// <summary>警告與錯誤訊息的前綴：<c>[Section] Key: </c>。</summary>
        protected string Prefix
        {
            get { return string.Format("[{0}] {1}: ", Section, Key); }
        }

        /// <summary>
        /// 子類別寫出 <c>Type</c> 行之後的內容：Bool／Enum 的 <c>Option</c>、數值的 <c>Min</c>／<c>Max</c>。
        /// </summary>
        /// <param name="lines">要附加的註解行（不含 <c>;</c>）。</param>
        protected virtual void WriteTypeDetails(IList<string> lines)
        {
        }

        /// <summary>
        /// 子類別從區塊讀出自己的欄位。在 <see cref="SetValueText"/> 之前呼叫，Enum 才有候選清單可比對。
        /// </summary>
        /// <param name="blocks">切好的區塊。</param>
        /// <param name="warnings">不含前綴的警告訊息。</param>
        internal virtual void ReadTypeDetails(ConfigCommentBlocks blocks, IList<string> warnings)
        {
        }

        /// <summary>
        /// 沒有預設值時把目前的值當預設值。只有具備預設值的型別（Bool、Enum）需要覆寫；呼叫前值必須合法。
        /// </summary>
        internal virtual void ApplyValueAsDefault()
        {
        }

        /// <summary>
        /// 依型別建立空的設定資料。
        /// </summary>
        public static ConfigData Create(ConfigKind kind)
        {
            switch (kind)
            {
                case ConfigKind.Int: return new ConfigInt();
                case ConfigKind.Double: return new ConfigDouble();
                case ConfigKind.Bool: return new ConfigBool();
                case ConfigKind.Enum: return new ConfigEnum();
                default: return new ConfigText();
            }
        }

        /// <summary>
        /// 由 ini 的一個 Key（註解 + 值）建立型別化的設定資料。不擲例外，所有問題都寫進 <paramref name="warnings"/>。
        /// <para>
        /// 結構化註解（第一個非空白行是 <c>Name:</c>）依 <c>Type</c> 決定型別，沒寫或認不出來時退回依值推斷；
        /// 非結構化註解整段當 <see cref="Description"/>，<c>{a|b|c}</c> 抽成 Enum 候選，型別依值推斷。
        /// </para>
        /// </summary>
        /// <param name="section">所屬 Section 名稱。</param>
        /// <param name="key">key 名稱。</param>
        /// <param name="value">值字串。</param>
        /// <param name="rawComments">key 上方的註解行，含不含 <c>;</c> 前綴皆可，但須保留縮排。</param>
        /// <param name="warnings">收集警告（含 <c>[Section] Key:</c> 前綴）；傳 <c>null</c> 表示不收集。</param>
        /// <param name="options">選用的解析行為；<c>null</c> 表示依規格解析。</param>
        /// <returns>對應型別的 <see cref="ConfigData"/>。</returns>
        public static ConfigData Parse(string section, string key, string value, IEnumerable<string> rawComments, IList<string> warnings,
            ConfigParseOptions options = null)
        {
            var local = new List<string>();
            var lines = ConfigCommentCodec.Strip(rawComments);

            var item = ConfigCommentCodec.IsStructured(lines)
                ? ParseStructured(value, lines, local)
                : ParseUnstructured(value, rawComments, local);

            item.Section = section ?? string.Empty;
            item.Key = key ?? string.Empty;
            if (string.IsNullOrEmpty(item.Name)) item.Name = options?.DefaultName?.Invoke(item.Key) ?? item.Key;

            if (!item.SetValueText(value))
                local.Add(string.Format("value '{0}' is not a valid {1}, kept as-is", value, item.Kind));
            else if (options != null && options.UseValueAsDefault)
                item.ApplyValueAsDefault();

            if (warnings != null)
            {
                foreach (var message in local) warnings.Add(item.Prefix + message);
            }
            return item;
        }

        /// <summary>結構化註解：依區塊建立物件，並對用錯型別的區塊記警告。</summary>
        private static ConfigData ParseStructured(string value, IList<string> lines, IList<string> warnings)
        {
            var blocks = ConfigCommentCodec.SplitBlocks(lines, warnings);

            ConfigKind kind;
            var typeText = blocks.FirstLine("Type");
            if (string.IsNullOrEmpty(typeText))
            {
                kind = ConfigCommentCodec.InferKind(value, blocks.Contains("Option"));
                warnings.Add(string.Format("Type block is missing, inferred as {0}", kind));
            }
            else if (!ConfigCommentCodec.TryParseKind(typeText, out kind))
            {
                kind = ConfigCommentCodec.InferKind(value, blocks.Contains("Option"));
                warnings.Add(string.Format("unknown Type '{0}', inferred as {1}", typeText, kind));
            }

            var item = Create(kind);
            item.Name = blocks.FirstLine("Name") ?? string.Empty;

            if (blocks.TryGet("Description", out string description)) item.Description = description.Trim();

            item.ReadTypeDetails(blocks, warnings);

            if (TryReadFlag(blocks, "Visible", warnings, out bool flag)) item.Visible = flag;
            if (TryReadFlag(blocks, "ReadOnly", warnings, out flag)) item.ReadOnly = flag;

            if (kind != ConfigKind.Enum && kind != ConfigKind.Bool && blocks.Contains("Option"))
                warnings.Add(string.Format("Option block is only for Enum/Bool, ignored for {0}", kind));

            if (kind != ConfigKind.Int && kind != ConfigKind.Double)
            {
                foreach (var name in new[] { "Min", "Max" })
                {
                    if (blocks.Contains(name))
                        warnings.Add(string.Format("{0} block is only for Int/Double, ignored for {1}", name, kind));
                }
            }

            if (blocks.TryGet("Type", out string typeBlock) && ConfigCommentCodec.SplitLines(typeBlock).Count > 1)
                warnings.Add(string.Format("extra lines after 'Type: {0}' are ignored", kind));

            return item;
        }

        /// <summary>讀 <c>Visible</c>／<c>ReadOnly</c> 旗標；沒寫回傳 <c>false</c>，值讀不出來時記警告並回傳 <c>false</c>。</summary>
        private static bool TryReadFlag(ConfigCommentBlocks blocks, string name, IList<string> warnings, out bool value)
        {
            value = false;
            var text = blocks.FirstLine(name);
            if (text == null) return false;
            if (ConfigCommentCodec.TryParseFlag(text, out value)) return true;

            warnings.Add(string.Format("{0} '{1}' is not a valid bool, ignored", name, text));
            return false;
        }

        /// <summary>非結構化註解：整段當說明、抽出 <c>{a|b|c}</c>、依值推斷型別。</summary>
        private static ConfigData ParseUnstructured(string value, IEnumerable<string> rawComments, IList<string> warnings)
        {
            var comment = ConfigCommentCodec.CleanComments(rawComments);
            var options = ConfigCommentCodec.ExtractInlineOptions(ref comment);
            var kind = ConfigCommentCodec.InferKind(value, options.Count > 0);

            var item = Create(kind);
            item.Description = comment;

            if (item is ConfigEnum enumItem)
            {
                foreach (var option in options) enumItem.Options.Add(new ConfigOption(option, string.Empty));
            }

            warnings.Add(string.Format("comment is not in structured format, type inferred as {0}", kind));
            return item;
        }
    }
}