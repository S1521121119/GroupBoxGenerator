using GroupBoxGenerator.Models;
using System.Text;

namespace GroupBoxGenerator.Ini
{
    /// <summary>
    /// <see cref="SectionModel"/> → ini 文字。<see cref="IniAnalyzer"/> 的反向。
    /// <para>
    /// 每個 Key 前面接一段 <see cref="IniCommentFormat"/> 的結構化註解，
    /// 因此產出的 ini 再餵回 Analysis 能還原型別、範圍與候選說明。
    /// </para>
    /// </summary>
    public static class IniWriter
    {
        /// <summary>
        /// 把 Section 寫成 ini 文字。
        /// </summary>
        /// <param name="model">來源資料，取自 Config 分頁當下內容。</param>
        /// <returns>ini 文字；<paramref name="model"/> 為 <c>null</c> 時回傳空字串。</returns>
        public static string Write(SectionModel model)
        {
            if (model == null) return string.Empty;

            var builder = new StringBuilder();

            if (!string.IsNullOrEmpty(model.Comment))
            {
                foreach (var line in model.Comment.Replace("\r\n", "\n").Split('\n'))
                {
                    builder.AppendLine("; " + line.Trim());
                }
            }

            builder.AppendLine("[" + model.Name + "]");

            foreach (var key in model.Keys)
            {
                builder.AppendLine();
                foreach (var line in IniCommentFormat.Emit(key)) builder.AppendLine(line);
                builder.AppendLine(key.KeyName + " = " + (key.Content ?? string.Empty));
            }

            return builder.ToString();
        }
    }
}