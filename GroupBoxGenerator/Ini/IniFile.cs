//=============================================================================================================================
//
//                                                  EDIT HISTORY FOR MODULE
//
//  This section contains comments describing changes made to the module.
//  Notice that changes are listed in chronological order.
//
//  Dependencies:
//  - ini-parser-netstandard (v2.5.3 or later)
//  - NuGet Install: Install-Package ini-parser-netstandard
//
//
//  when            ver             who                     what, where, why
//  ----------      ----------      ----------------        -------------------------------------------------------------------
//  2023-06-30      0.00.001        Jeff.WK.Lin             Review and Edit
//  2023-08-15      0.00.002        Jeff.WK.Lin             Add Write lock
//  2023-09-18      0.00.003        Jeff.WK.Lin             Rename Int32 => I32, Byte => I8, Double => F32
//                                                          Make Bool Read is Int, the judgement is if value > 0
//  2023-10-26      0.00.004        Jeff.WK.Lin             Modify layout
//  2023-11-24      0.00.005        Jeff.WK.Lin             Rename Path => FilePath
//  2024-02-26      0.00.006        Jeff.WK.Lin             Add feature "If the default value is used when reading data, write the value"
//  2024-02-27      0.00.007        Jeff.WK.Lin             Remove ReadI32 parsing method
//  2024-03-11      0.00.008        Jeff.WK.Lin             Spell Checker
//  2024-06-12      0.00.009        Jeff.WK.Lin             Change namespace to Aggregate.UtilityFiles
//  2024-06-17      0.00.011        Jeff.WK.Lin             Rename ConfigFile to IniFile
//  2024-07-17      0.00.012        Jeff.WK.Lin             Change create directory and file timing
//  2024-07-19      0.00.013        Jeff.WK.Lin             Add ReadValue overload method
//  2024-08-08      0.00.014        Jeff.WK.Lin             Add HasSection method
//  2026-02-26      0.00.015        Jeff.WK.Lin             ** Refactor: Update comments to reflect IniParser usage,
//                                                          translate Chinese to English, and add dependency info.
//  2026-03-02      0.00.016        Jeff.WK.Lin             Introduce IsSectionExist, IsKeyExist, GetSectionComment, GetKeyComment
//  2026-03-05      0.00.017        Jeff.WK.Lin             fixed in read string and set default value if key not found.
//  2026-05-19      0.00.018        Jeff.WK.Lin             1. Add overwrite parameter to WriteSectionComment and WriteKeyComment.
//                                                          2. Add DeleteSectionComment and DeleteKeyComment methods.
//  2026-05-21      0.00.019        Jeff.WK.Lin             Add XML documentation comments in traditional Chinese.
//  2026-08-21      0.00.020        Jeff.WK.Lin             1. Always write boolean values as "true"/"false".
//                                                          2. ReadBool normalizes non-standard text (1/0, True) back to the file.
//
//=============================================================================================================================

using IniParser;
using IniParser.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace AggregateUtilityCore.UtilityFiles
{
    /// <summary>
    /// 提供使用 IniParser 函式庫讀取與寫入 INI 檔案的工具方法。
    /// </summary>
    public class IniFile
    {
        private static readonly object _lock = new object();
        private readonly FileIniDataParser _parser;

        /// <summary>
        /// INI 檔案中代表 <see langword="true"/> 的標準文字。
        /// </summary>
        public const string TRUE_TEXT = "true";

        /// <summary>
        /// INI 檔案中代表 <see langword="false"/> 的標準文字。
        /// </summary>
        public const string FALSE_TEXT = "false";

        /// <summary>
        /// 初始化 <see cref="IniFile"/> 類別的新執行個體。
        /// </summary>
        /// <param name="filePath">要讀取與寫入的 INI 檔案路徑。</param>
        public IniFile(string filePath)
        {
            // Convert to the full path. Because of backward compatibility,
            // the win32 functions tend to assume the path should be the
            // root Windows directory if it is not specified. By calling
            // GetFullPath, we make sure we are always passing the full path.
            FilePath = Path.GetFullPath(filePath);

            var folderPath = Path.GetDirectoryName(FilePath);
            if (!string.IsNullOrEmpty(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            _parser = new FileIniDataParser();
            // Configure comment string, usually INI files use semicolon (;) or hash (#)
            _parser.Parser.Configuration.CommentString = ";";
        }

        /// <summary>
        /// 內部輔助方法：安全地讀取 INI 資料。若檔案不存在則回傳空的 <see cref="IniData"/>。
        /// </summary>
        private IniData GetIniData(string filePath)
        {
            if (File.Exists(filePath))
            {
                return _parser.ReadFile(filePath);
            }
            return new IniData();
        }

        /// <summary>
        /// 取得目前實例正在操作的 INI 檔案完整路徑。
        /// </summary>
        public string FilePath { get; }

        /// <summary>
        /// 產生 KeyNotFound 異常的描述字串。
        /// </summary>
        private string ExceptionString(string sectionName, string keyName)
        {
            return $"-- [{sectionName}] {keyName} -- Cannot be found in Config File. \n Path:\"{FilePath}\"";
        }

        #region Read Value Methods

        /// <summary>
        /// 檢查指定的區段 (Section) 是否存在於 INI 檔案中。
        /// </summary>
        /// <param name="section">區段名稱。</param>
        /// <returns>若存在則回傳 true。</returns>
        public bool IsSectionExist(string section)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);
                return data.Sections.ContainsSection(section);
            }
        }

        /// <summary>
        /// 檢查指定的鍵 (Key) 是否存在於指定的區段中。
        /// </summary>
        /// <param name="section">區段名稱。</param>
        /// <param name="key">鍵名。</param>
        /// <returns>若存在則回傳 true。</returns>
        public bool IsKeyExist(string section, string key)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);

                // First check if the section exists to avoid a KeyNotFoundException
                if (!data.Sections.ContainsSection(section))
                {
                    return false;
                }

                return data[section].ContainsKey(key);
            }
        }

        /// <summary>
        /// 從特定的 INI 檔案讀取字串值，若找不到則回傳並寫入預設值。
        /// </summary>
        internal string ReadValue(string section, string key, string filePath, string defaultValue = "")
        {
            lock (_lock)
            {
                var data = GetIniData(filePath);
                if (data.Sections.ContainsSection(section) && data[section].ContainsKey(key))
                {
                    return data[section][key];
                }
                else
                {
                    WriteValue(section, key, filePath, defaultValue);
                }
                return defaultValue;
            }
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，並作為 <see cref="string"/> 回傳，若找不到則回傳並寫入預設值。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">若找不到鍵時的回傳預設值。</param>
        /// <returns>讀取到的值或預設值。</returns>
        public string ReadValue(string sectionName, string keyName, string defaultValue = "")
        {
            return ReadString(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，並作為 <see cref="bool"/> 回傳，若找不到則回傳並寫入預設值。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">若找不到鍵時的回傳預設值。</param>
        /// <returns>布林值。</returns>
        public bool ReadValue(string sectionName, string keyName, bool defaultValue)
        {
            return ReadBool(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，並作為 <see cref="byte"/> 回傳，若找不到則回傳並寫入預設值。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">若找不到鍵時的回傳預設值。</param>
        /// <returns>位元組值。</returns>
        public byte ReadValue(string sectionName, string keyName, byte defaultValue)
        {
            return ReadI8(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，並作為 <see cref="int"/> 回傳，若找不到則回傳並寫入預設值。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">若找不到鍵時的回傳預設值。</param>
        /// <returns>整數值。</returns>
        public int ReadValue(string sectionName, string keyName, int defaultValue)
        {
            return ReadI32(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，並作為 <see cref="double"/> 回傳，若找不到則回傳並寫入預設值。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">若找不到鍵時的回傳預設值。</param>
        /// <returns>倍精度浮點數值。</returns>
        public double ReadValue(string sectionName, string keyName, double defaultValue)
        {
            return ReadF32(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="string"/> 回傳，若找不到則拋出異常。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <returns>讀取到的字串值。</returns>
        /// <exception cref="KeyNotFoundException">當找不到指定鍵時拋出。</exception>
        public string ReadString(string sectionName, string keyName)
        {
            return ReadString(sectionName, keyName, default, true);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="string"/> 回傳，若找不到則回傳並寫入預設值。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">若找不到鍵，則將此預設值寫入檔案並回傳。</param>
        /// <returns>讀取到的值或預設值。</returns>
        public string ReadString(string sectionName, string keyName, string defaultValue)
        {
            return ReadString(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 內部讀取字串的核心方法。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="defaultValue">預設值。</param>
        /// <param name="throwIfNotExist">若找不到是否拋出異常。</param>
        /// <returns>字串值。</returns>
        /// <exception cref="KeyNotFoundException"></exception>
        private string ReadString(string sectionName, string keyName, string defaultValue, bool throwIfNotExist)
        {
            lock (_lock)
            {
                // 1. Get current INI data (assumes FilePath is set)
                var data = GetIniData(FilePath);

                // 2. Determine if Section and Key both exist
                bool exist = data.Sections.ContainsSection(sectionName) &&
                             data[sectionName].ContainsKey(keyName);

                if (exist)
                {
                    return data[sectionName][keyName];
                }

                // 3. Logic when it does not exist
                if (throwIfNotExist)
                {
                    throw new KeyNotFoundException(ExceptionString(sectionName, keyName));
                }
                else
                {
                    // 4. Automatically fill in the default value (Optimization: directly modify data in memory and save)
                    if (!data.Sections.ContainsSection(sectionName))
                    {
                        data.Sections.AddSection(sectionName);
                    }
                    data[sectionName][keyName] = defaultValue;

                    _parser.WriteFile(FilePath, data);

                    return defaultValue;
                }
            }
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="bool"/> 回傳，若找不到則拋出異常。
        /// </summary>
        public bool ReadBool(string sectionName, string keyName)
        {
            return ReadBool(sectionName, keyName, default, true);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="bool"/> 回傳，若找不到則寫入預設值。
        /// </summary>
        public bool ReadBool(string sectionName, string keyName, bool defaultValue)
        {
            return ReadBool(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 內部讀取布林值的核心方法。支援 "true/false"、"1/0" 等格式，
        /// 並會將非標準的寫法正規化為 <see cref="TRUE_TEXT"/> / <see cref="FALSE_TEXT"/> 後寫回檔案。
        /// </summary>
        private bool ReadBool(string sectionName, string keyName, bool defaultValue, bool throwIfNotExist)
        {
            string strValue = ReadString(sectionName, keyName, ToBoolText(defaultValue), throwIfNotExist);

            // Support "true"/"false" (case-insensitive), plus "1"/"0" as per C++ habit
            if (TryParseBool(strValue, out bool result))
            {
                // Normalize the stored text (e.g. "1", "0", "True") back to the standard one.
                if (!string.Equals(strValue, ToBoolText(result), StringComparison.Ordinal))
                {
                    TryWriteValue(sectionName, keyName, ToBoolText(result));
                }

                return result;
            }

            if (throwIfNotExist)
            {
                throw new FormatException($"INI format error: The value '{strValue}' of [{sectionName}] {keyName} cannot be converted to boolean.");
            }

            TryWriteValue(sectionName, keyName, ToBoolText(defaultValue));
            return defaultValue;
        }

        /// <summary>
        /// 將布林值轉換為 INI 檔案中的標準文字。
        /// </summary>
        /// <param name="value">布林值。</param>
        /// <returns><see cref="TRUE_TEXT"/> 或 <see cref="FALSE_TEXT"/>。</returns>
        private static string ToBoolText(bool value)
        {
            return value ? TRUE_TEXT : FALSE_TEXT;
        }

        /// <summary>
        /// 嘗試將字串解析為布林值，支援 "true"/"false"（不分大小寫）與 "1"/"0"。
        /// </summary>
        /// <param name="strValue">要解析的字串。</param>
        /// <param name="result">解析結果。</param>
        /// <returns>可解析時為 <see langword="true"/>。</returns>
        private static bool TryParseBool(string strValue, out bool result)
        {
            if (bool.TryParse(strValue, out result))
            {
                return true;
            }

            // Extra support for "1" and "0" as per C++ habit
            if (strValue == "1")
            {
                result = true;
                return true;
            }

            if (strValue == "0")
            {
                result = false;
                return true;
            }

            result = false;
            return false;
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="byte"/> 回傳，若找不到則拋出異常。
        /// </summary>
        public byte ReadI8(string sectionName, string keyName)
        {
            return ReadI8(sectionName, keyName, default, true);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="byte"/> 回傳，若找不到則寫入預設值。
        /// </summary>
        public byte ReadI8(string sectionName, string keyName, byte defaultValue)
        {
            return ReadI8(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 內部讀取 8 位元整數的核心方法。
        /// </summary>
        private byte ReadI8(string sectionName, string keyName, byte defaultValue, bool throwIfNotExist)
        {
            lock (_lock)
            {
                var data = GetIniData(FilePath);

                bool exist = data.Sections.ContainsSection(sectionName) &&
                             data[sectionName].ContainsKey(keyName);

                if (exist)
                {
                    string tempResult = data[sectionName][keyName];

                    if (byte.TryParse(tempResult, out byte result))
                    {
                        return result;
                    }
                    else
                    {
                        throw new FormatException($"Cannot parse value '{tempResult}' to Byte.");
                    }
                }

                if (throwIfNotExist)
                {
                    throw new KeyNotFoundException(ExceptionString(sectionName, keyName));
                }
                else
                {
                    // Write default value and save
                    if (!data.Sections.ContainsSection(sectionName))
                    {
                        data.Sections.AddSection(sectionName);
                    }
                    data[sectionName][keyName] = defaultValue.ToString();

                    _parser.WriteFile(FilePath, data);

                    return defaultValue;
                }
            }
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="int"/> 回傳，若找不到則拋出異常。
        /// </summary>
        public int ReadI32(string sectionName, string keyName)
        {
            return ReadI32(sectionName, keyName, default, true);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="int"/> 回傳，若找不到則寫入預設值。
        /// </summary>
        public int ReadI32(string sectionName, string keyName, int defaultValue)
        {
            return ReadI32(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 內部讀取 32 位元整數的核心方法。
        /// </summary>
        private int ReadI32(string sectionName, string keyName, int defaultValue, bool throwIfNotExist)
        {
            string strValue = ReadString(sectionName, keyName, defaultValue.ToString(), throwIfNotExist);

            if (int.TryParse(strValue, out int result))
            {
                return result;
            }

            // If format is incorrect and strict mode is on, throw exception
            if (throwIfNotExist)
            {
                throw new FormatException($"INI format error: The value '{strValue}' of [{sectionName}] {keyName} cannot be converted to integer.");
            }

            // If format is incorrect but not in strict mode, overwrite with default and return it
            WriteValue(sectionName, keyName, defaultValue.ToString());
            return defaultValue;
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="double"/> 回傳，若找不到則拋出異常。
        /// </summary>
        public double ReadF32(string sectionName, string keyName)
        {
            return ReadF32(sectionName, keyName, default, true);
        }

        /// <summary>
        /// 讀取指定區段與鍵的值，作為 <see cref="double"/> 回傳，若找不到則寫入預設值。
        /// </summary>
        public double ReadF32(string sectionName, string keyName, double defaultValue)
        {
            return ReadF32(sectionName, keyName, defaultValue, false);
        }

        /// <summary>
        /// 內部讀取雙精度浮點數的核心方法。
        /// </summary>
        private double ReadF32(string sectionName, string keyName, double defaultValue, bool throwIfNotExist)
        {
            string strValue = ReadString(sectionName, keyName, defaultValue.ToString(), throwIfNotExist);
            if (double.TryParse(strValue, out double result))
            {
                return result;
            }

            if (throwIfNotExist)
            {
                throw new FormatException($"INI format error: The value '{strValue}' of [{sectionName}] {keyName} cannot be converted to double.");
            }

            WriteValue(sectionName, keyName, defaultValue.ToString());
            return defaultValue;
        }

        /// <summary>
        /// 取得指定區段的註解。
        /// 若區段不存在或無註解，則回傳空字串。
        /// </summary>
        public string GetSectionComment(string section)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);

                if (!data.Sections.ContainsSection(section))
                {
                    return string.Empty;
                }

                var sectionData = data.Sections.GetSectionData(section);
                return string.Join(Environment.NewLine, sectionData.Comments);
            }
        }

        /// <summary>
        /// 取得指定鍵的註解。
        /// 若區段或鍵不存在，則回傳空字串。
        /// </summary>
        public string GetKeyComment(string section, string key)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);

                if (!data.Sections.ContainsSection(section) || !data[section].ContainsKey(key))
                {
                    return string.Empty;
                }

                var keyData = data[section].GetKeyData(key);
                return string.Join(Environment.NewLine, keyData.Comments);
            }
        }

        #endregion Read Value Methods

        #region Get Key/Section Names

        /// <summary>
        /// 取得 INI 檔案中特定區段下的所有鍵名。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <returns>鍵名陣列。</returns>
        public string[] GetKeyNames(string sectionName)
        {
            lock (_lock)
            {
                var data = GetIniData(FilePath);
                if (data.Sections.ContainsSection(sectionName))
                {
                    // Get all Key names under the section using LINQ
                    return data[sectionName].Select(k => k.KeyName).ToArray();
                }
                return new string[0]; // Return empty array if section not found
            }
        }

        /// <summary>
        /// 取得 INI 檔案中所有的區段名稱。
        /// </summary>
        /// <returns>區段名稱陣列。</returns>
        public string[] GetSectionNames()
        {
            lock (_lock)
            {
                var data = GetIniData(FilePath);
                // Convert Section names directly to array using LINQ
                return data.Sections.Select(s => s.SectionName).ToArray();
            }
        }

        /// <summary>
        /// 檢查指定的區段是否存在。
        /// </summary>
        public bool HasSection(string sectionName)
        {
            lock (_lock)
            {
                var data = GetIniData(FilePath);
                return data.Sections.ContainsSection(sectionName);
            }
        }

        #endregion Get Key/Section Names

        #region Write Methods

        /// <summary>
        /// 將字串值寫入指定的 INI 檔案。
        /// </summary>
        internal void WriteValue(string section, string key, string value, string filePath)
        {
            lock (_lock)
            {
                var data = GetIniData(filePath);
                data[section][key] = value;
                _parser.WriteFile(filePath, data);
            }
        }

        /// <summary>
        /// 嘗試將字串值寫入 INI 檔案，寫入失敗時忽略錯誤。
        /// 供正規化等非必要的寫入使用，避免因檔案唯讀或被鎖定而中斷讀取。
        /// </summary>
        /// <param name="section">區段名稱。</param>
        /// <param name="key">鍵名。</param>
        /// <param name="value">要寫入的字串值。</param>
        /// <returns>寫入成功時為 <see langword="true"/>。</returns>
        private bool TryWriteValue(string section, string key, string value)
        {
            try
            {
                WriteValue(section, key, value);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 將 <see cref="string"/> 值寫入 INI 檔案。
        /// </summary>
        /// <param name="section">區段名稱。</param>
        /// <param name="key">鍵名。</param>
        /// <param name="value">要寫入的字串值。</param>
        public void WriteValue(string section, string key, string value)
        {
            if (string.IsNullOrEmpty(FilePath))
            {
                throw new ArgumentNullException(nameof(FilePath), "INI file path has not been set.");
            }

            WriteValue(section, key, value, FilePath);
        }

        /// <summary>
        /// 將 <see cref="bool"/> 值寫入 INI 檔案（轉換為 <see cref="TRUE_TEXT"/> 或 <see cref="FALSE_TEXT"/>）。
        /// </summary>
        /// <param name="sectionName">區段名稱。</param>
        /// <param name="keyName">鍵名。</param>
        /// <param name="value">要寫入的布林值。</param>
        public void WriteValue(string sectionName, string keyName, bool value)
        {
            WriteValue(sectionName, keyName, ToBoolText(value));
        }

        /// <summary>
        /// 將 <see cref="short"/> 值寫入 INI 檔案。
        /// </summary>
        public void WriteValue(string sectionName, string keyName, short value)
        {
            WriteValue(sectionName, keyName, (int)value);
        }

        /// <summary>
        /// 將 <see cref="int"/> 值寫入 INI 檔案。
        /// </summary>
        public void WriteValue(string sectionName, string keyName, int value)
        {
            WriteValue(sectionName, keyName, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 將 <see cref="float"/> 值寫入 INI 檔案。
        /// </summary>
        public void WriteValue(string sectionName, string keyName, float value)
        {
            WriteValue(sectionName, keyName, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 將 <see cref="double"/> 值寫入 INI 檔案。
        /// </summary>
        public void WriteValue(string sectionName, string keyName, double value)
        {
            WriteValue(sectionName, keyName, value.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// 為指定的區段寫入註解。
        /// </summary>
        /// <param name="section">區段名稱。</param>
        /// <param name="comment">註解文字。若為 null 或空字串則會清除現有註解。</param>
        /// <param name="overwrite">若為 true，則覆蓋現有註解。</param>
        public void WriteSectionComment(string section, string comment, bool overwrite = false)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);

                // If section does not exist, it must be created before adding a comment
                if (!data.Sections.ContainsSection(section))
                {
                    data.Sections.AddSection(section);
                }

                var sectionData = data.Sections.GetSectionData(section);

                // Logic for handling "no overwrite":
                if (!overwrite && sectionData.Comments.Count > 0)
                {
                    return;
                }

                sectionData.Comments.Clear();

                if (!string.IsNullOrEmpty(comment))
                {
                    // Split by newlines to support multi-line comments in IniParser's List<string>
                    var lines = comment.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    sectionData.Comments.AddRange(lines);
                }

                _parser.WriteFile(targetPath, data);
            }
        }

        /// <summary>
        /// 為指定的鍵寫入註解。
        /// </summary>
        /// <param name="section">區段名稱。</param>
        /// <param name="key">鍵名。</param>
        /// <param name="comment">註解文字。</param>
        /// <param name="overwrite">若為 true，則覆蓋現有註解。</param>
        public void WriteKeyComment(string section, string key, string comment, bool overwrite = false)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);

                // 1. Ensure that both the Section and Key exist (regardless of whether overwrite is required; create them if they don't exist).
                if (!data.Sections.ContainsSection(section))
                {
                    data.Sections.AddSection(section);
                }
                if (!data[section].ContainsKey(key))
                {
                    data[section].AddKey(key, "");
                }

                var keyData = data[section].GetKeyData(key);

                // 2. Logic for handling "no overwrite":
                // If no overwrite is needed (overwrite = false), and an annotation already exists (Count > 0), exit directly.
                if (!overwrite && keyData.Comments.Count > 0)
                {
                    return;
                }

                // 3. Execute write/overwrite logic
                keyData.Comments.Clear(); // Clear old comments

                if (!string.IsNullOrEmpty(comment))
                {
                    var lines = comment.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
                    keyData.Comments.AddRange(lines);
                }

                _parser.WriteFile(targetPath, data);
            }
        }

        #endregion Write Methods

        #region Remove Methods

        /// <summary>
        /// 清除指定區段的所有註解。
        /// </summary>
        public void DeleteSectionComment(string section)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);
                if (data.Sections.ContainsSection(section))
                {
                    data.Sections.GetSectionData(section).Comments.Clear();
                    _parser.WriteFile(targetPath, data);
                }
            }
        }

        /// <summary>
        /// 清除指定鍵的所有註解。
        /// </summary>
        public void DeleteKeyComment(string section, string key)
        {
            string targetPath = FilePath;
            if (string.IsNullOrEmpty(targetPath))
            {
                throw new ArgumentNullException(nameof(FilePath));
            }

            lock (_lock)
            {
                var data = GetIniData(targetPath);
                if (data.Sections.ContainsSection(section) && data[section].ContainsKey(key))
                {
                    data[section].GetKeyData(key).Comments.Clear();
                    _parser.WriteFile(targetPath, data);
                }
            }
        }

        /// <summary>
        /// 從指定區段中移除特定的鍵。
        /// </summary>
        public void RemoveKey(string sectionName, string keyName)
        {
            lock (_lock)
            {
                var data = GetIniData(FilePath);
                if (data.Sections.ContainsSection(sectionName) && data[sectionName].ContainsKey(keyName))
                {
                    data[sectionName].RemoveKey(keyName);
                    _parser.WriteFile(FilePath, data);
                }
            }
        }

        /// <summary>
        /// 從 INI 檔案中移除指定的區段。
        /// </summary>
        public void RemoveSection(string sectionName)
        {
            lock (_lock)
            {
                var data = GetIniData(FilePath);
                if (data.Sections.ContainsSection(sectionName))
                {
                    data.Sections.RemoveSection(sectionName);
                    _parser.WriteFile(FilePath, data);
                }
            }
        }

        #endregion Remove Methods
    }
}