using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace MantapBasesWebForm
{
    public static class Util
    {
        public static string Initials(string name, string fallback)
        {
            var parts = (name ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = string.Concat(parts.Take(2).Select(p => char.ToUpper(p[0]).ToString()));
            return initials.Length == 0 ? fallback : initials;
        }

        public static string TimeAgo(DateTime utc)
        {
            TimeSpan span = DateTime.UtcNow - utc;
            if (span.TotalMinutes < 1) return "just now";
            if (span.TotalMinutes < 60) { int m = (int)span.TotalMinutes; return m + " min" + (m == 1 ? "" : "s") + " ago"; }
            if (span.TotalHours < 24) { int h = (int)span.TotalHours; return h + " hr" + (h == 1 ? "" : "s") + " ago"; }
            int d = (int)span.TotalDays;
            return d + " day" + (d == 1 ? "" : "s") + " ago";
        }

        /// <summary>Escapes a value so it can sit inside a single-quoted JavaScript string.</summary>
        public static string JsString(string value)
        {
            if (value == null) return "";
            return value.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", " ").Replace("\n", " ");
        }

        public static string Csv(string value)
        {
            value = value ?? "";
            // Stop spreadsheet programs from running cells that start with a formula character
            if (value.Length > 0 && "=+-@".IndexOf(value[0]) >= 0) value = "'" + value;
            return value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0
                ? "\"" + value.Replace("\"", "\"\"") + "\""
                : value;
        }

        public static string CsvLine(params string[] cells)
        {
            return string.Join(",", cells.Select(Csv));
        }

        /// <summary>Sends a CSV file (UTF-8 with a BOM so Excel shows accents correctly) and ends the request.</summary>
        public static void SendCsv(HttpResponse response, string text, string fileName)
        {
            byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(text)).ToArray();
            response.Clear();
            response.ContentType = "text/csv; charset=utf-8";
            response.AddHeader("Content-Disposition", "attachment; filename=\"" + fileName + "\"");
            response.BinaryWrite(bytes);
            response.Flush();
            response.End();
        }

        public static string Invariant(double value, string format)
        {
            return value.ToString(format, CultureInfo.InvariantCulture);
        }
    }

    /// <summary>One-time messages that survive a redirect (stored in the session).</summary>
    public static class Flash
    {
        public static void Set(string key, string message)
        {
            HttpContext.Current.Session["flash_" + key] = message;
        }

        public static string Take(string key)
        {
            var session = HttpContext.Current.Session;
            if (session == null) return null;
            string value = session["flash_" + key] as string;
            session.Remove("flash_" + key);
            return string.IsNullOrEmpty(value) ? null : value;
        }
    }
}
