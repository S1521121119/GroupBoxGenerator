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
//  2026-12-04      0.00.002        Jeff.WK.Lin             Pass parse options through Parse, Load and FromIniData
//  2026-12-06      0.00.003        Jeff.WK.Lin             Add HasDroppedContent to flag content lost while parsing
//
//=============================================================================================================================

using IniParser.Model;
using IniParser.Parser;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace IniUiGenerator.Core.IniConfig
{
    /// <summary>
    /// 整份 ini 檔的型別化內容：Sections → <see cref="ConfigData"/>。
    /// <para>
    /// 讀取交給 IniParser，匯出也經由 IniParser 的預設格式器，因此輸出格式與 <c>IniFile</c> 寫出的檔案一致
    /// （<c>; 註解</c>、<c>key = value</c>）。
    /// </para>
    /// </summary>
    public class ConfigDocument
    {
        /// <summary>
        /// 建立空的文件。
        /// </summary>
        public ConfigDocument()
        {
            Sections = new List<ConfigSection>();
        }

        /// <summary>
        /// 解析時是否有內容被丟掉（Section 外的 key、解析器回報的無效行或重複 key）。
        /// 為 <c>true</c> 時重新匯出會遺失資料。
        /// </summary>
        public bool HasDroppedContent { get; private set; }

        /// <summary>所有 Section，順序同 ini 原始順序。</summary>
        public List<ConfigSection> Sections { get; private set; }

        /// <summary>所有 Section 底下的設定資料攤平成一串。</summary>
        public IEnumerable<ConfigData> AllItems
        {
            get { return Sections.SelectMany(x => x.Items); }
        }

        /// <summary>依名稱（區分大小寫）找 Section；找不到時為 <c>null</c>。</summary>
        public ConfigSection GetSection(string name)
        {
            return Sections.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.Ordinal));
        }

        /// <summary>依名稱找 Section，找不到就在最後新增一個。</summary>
        public ConfigSection GetOrAddSection(string name)
        {
            var section = GetSection(name);
            if (section != null) return section;

            section = new ConfigSection(name);
            Sections.Add(section);
            return section;
        }

        /// <summary>依 Section 與 key 名稱找設定資料；找不到時為 <c>null</c>。</summary>
        public ConfigData Find(string section, string key)
        {
            var target = GetSection(section);
            return target?.Find(key);
        }

        /// <summary>依 Section 與 key 名稱找指定型別的設定資料；找不到或型別不符時為 <c>null</c>。</summary>
        public T Find<T>(string section, string key) where T : ConfigData
        {
            return Find(section, key) as T;
        }

        /// <summary>
        /// 檢查所有設定資料（見 <see cref="ConfigData.Validate"/>）。
        /// </summary>
        /// <returns>所有錯誤訊息；沒有錯誤時為空清單。</returns>
        public IList<string> Validate()
        {
            return AllItems.SelectMany(x => x.Validate()).ToList();
        }

        #region Read

        /// <summary>
        /// 解析 ini 文字。不擲例外：解析錯誤、規範外的寫法、不合法的值都寫進 <paramref name="warnings"/>。
        /// </summary>
        /// <param name="iniText">ini 原始文字。</param>
        /// <param name="warnings">回傳警告訊息。</param>
        /// <param name="options">選用的解析行為；<c>null</c> 表示依規格解析。</param>
        /// <returns>解析結果；文字無法解析時為空文件。</returns>
        public static ConfigDocument Parse(string iniText, out IList<string> warnings, ConfigParseOptions options = null)
        {
            var parser = new IniDataParser();
            parser.Configuration.CommentString = ";";
            parser.Configuration.ThrowExceptionsOnError = false;
            parser.Configuration.SkipInvalidLines = true;

            IniData data;
            try
            {
                data = parser.Parse(iniText ?? string.Empty);
            }
            catch (Exception ex)
            {
                warnings = new List<string> { "ini parse failed: " + ex.Message };
                return new ConfigDocument { HasDroppedContent = true };
            }

            var document = FromIniData(data, out warnings, options);
            if (parser.HasError)
            {
                document.HasDroppedContent = true;
                var index = 0;
                foreach (var error in parser.Errors) warnings.Insert(index++, "ini parse: " + error.Message);
            }
            return document;
        }

        /// <summary>
        /// 由 IniParser 的 <see cref="IniData"/> 建立文件。不在任何 Section 底下的 key 會被略過並記警告。
        /// </summary>
        /// <param name="data">IniParser 讀到的資料。</param>
        /// <param name="warnings">回傳警告訊息。</param>
        /// <param name="options">選用的解析行為；<c>null</c> 表示依規格解析。</param>
        public static ConfigDocument FromIniData(IniData data, out IList<string> warnings, ConfigParseOptions options = null)
        {
            warnings = new List<string>();
            var document = new ConfigDocument();
            if (data == null) return document;

            if (data.Global != null && data.Global.Count > 0)
            {
                document.HasDroppedContent = true;
                warnings.Add(string.Format("{0} key(s) outside any section are ignored", data.Global.Count));
            }

            foreach (SectionData sectionData in data.Sections)
            {
                var section = document.GetOrAddSection(sectionData.SectionName);
                section.Comment = ConfigCommentCodec.CleanComments(sectionData.Comments);

                foreach (KeyData keyData in sectionData.Keys)
                {
                    section.Add(ConfigData.Parse(sectionData.SectionName, keyData.KeyName, keyData.Value,
                        keyData.Comments, warnings, options));
                }
            }

            return document;
        }

        /// <summary>
        /// 讀檔並解析。編碼依 BOM 判斷，沒有 BOM 時視為 UTF-8。
        /// </summary>
        /// <param name="path">ini 檔路徑。</param>
        /// <param name="warnings">回傳警告訊息。</param>
        /// <param name="options">選用的解析行為；<c>null</c> 表示依規格解析。</param>
        /// <exception cref="FileNotFoundException">檔案不存在。</exception>
        public static ConfigDocument Load(string path, out IList<string> warnings, ConfigParseOptions options = null)
        {
            return Parse(File.ReadAllText(path), out warnings, options);
        }

        #endregion Read

        #region Write

        /// <summary>
        /// 轉成 IniParser 的 <see cref="IniData"/>。Key 註解為 <see cref="ConfigData.ToCommentLines"/>，
        /// Section 註解每行前面補一個空白。同名 Section 會合併，同名 key 以後者為準。
        /// </summary>
        public IniData ToIniData()
        {
            var data = new IniData();
            data.Configuration.CommentString = ";";

            foreach (var section in Sections)
            {
                data.Sections.AddSection(section.Name);
                var sectionData = data.Sections.GetSectionData(section.Name);

                foreach (var line in ConfigCommentCodec.SplitLines(section.Comment))
                    sectionData.Comments.Add(" " + line);

                foreach (var item in section.Items)
                {
                    var keyData = new KeyData(item.Key) { Value = item.ValueText };
                    keyData.Comments.AddRange(item.ToCommentLines());
                    if (!sectionData.Keys.AddKey(keyData)) sectionData.Keys.SetKeyData(keyData);
                }
            }

            return data;
        }

        /// <summary>
        /// 匯出成 ini 文字。
        /// </summary>
        public string ToText()
        {
            return ToIniData().ToString();
        }

        /// <summary>
        /// 匯出成 ini 檔，必要時建立資料夾。
        /// </summary>
        /// <param name="path">ini 檔路徑，已存在時覆寫。</param>
        /// <param name="encoding">檔案編碼；<c>null</c> 時用帶 BOM 的 UTF-8，與 IniParser 寫檔的預設一致。</param>
        public void Save(string path, Encoding encoding = null)
        {
            var fullPath = Path.GetFullPath(path);
            var folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

            File.WriteAllText(fullPath, ToText(), encoding ?? Encoding.UTF8);
        }

        #endregion Write
    }
}