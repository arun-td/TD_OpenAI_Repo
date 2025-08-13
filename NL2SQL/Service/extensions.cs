using System.Text.RegularExpressions;

namespace NL2SQL.Service
{
    public static class extensions
    
    {
        public static string SanitizeSql(this string json)
        {
            return json.Replace("\r", string.Empty)
                .Replace("\n", " ")
                .Replace("\t", string.Empty)
                .Replace("sql", string.Empty)
                .Replace("```", string.Empty);
        }

        public static string SanitizeMarkdown(this string json)
        {
            return json.Replace("\r", string.Empty)
                .Replace("markdown", string.Empty)
                .Replace("```", string.Empty);
        }


    }
}
