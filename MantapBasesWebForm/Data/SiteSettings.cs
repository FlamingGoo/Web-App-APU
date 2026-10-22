using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Web;

namespace MantapBasesWebForm
{
    /// <summary>
    /// All admin-editable settings. Each property is stored as one row in the Settings
    /// table (the key is the property name). The values below are the defaults.
    /// </summary>
    public class SiteSettings
    {
        // ----- General -----
        public string PortalSubtitle { get; set; }
        public string SchoolName { get; set; }
        public string CurriculumLabel { get; set; }
        public string AcademicYear { get; set; }
        public string SupportEmail { get; set; }

        // ----- Learning and quizzes -----
        public int TargetMastery { get; set; }
        public int PassMark { get; set; }
        public int QuestionsPerQuiz { get; set; }
        public int TimeLimitMinutes { get; set; }      // 0 = no time limit
        public int MaxAttempts { get; set; }           // 0 = unlimited
        public bool ShuffleQuestions { get; set; }
        public bool ShowAnswersAfterQuiz { get; set; }
        public int AlertPassRate { get; set; }
        public int AlertMinResponses { get; set; }

        // ----- Access and security -----
        public bool AllowRegistration { get; set; }
        public int MinPasswordLength { get; set; }
        public string AllowedEmailDomain { get; set; }   // blank = any domain
        public int SessionTimeoutMinutes { get; set; }

        // ----- Dashboard -----
        public int RecentRows { get; set; }
        public bool ShowTeachingTips { get; set; }
        public string TeachingTip { get; set; }

        public SiteSettings()
        {
            PortalSubtitle = "SPM MATH PORTAL";
            SchoolName = "MantapBases School";
            CurriculumLabel = "SPM 2025";
            AcademicYear = "2026";
            SupportEmail = "";

            TargetMastery = 70;
            PassMark = 50;
            QuestionsPerQuiz = 10;
            TimeLimitMinutes = 20;
            MaxAttempts = 3;
            ShuffleQuestions = true;
            ShowAnswersAfterQuiz = true;
            AlertPassRate = 40;
            AlertMinResponses = 5;

            AllowRegistration = true;
            MinPasswordLength = 8;
            AllowedEmailDomain = "";
            SessionTimeoutMinutes = 120;

            RecentRows = 5;
            ShowTeachingTips = true;
            TeachingTip = "Use the place value grid method to help students grasp Base 2 to Base 8 conversion via 3-bit grouping.";
        }
    }

    /// <summary>Reads and writes SiteSettings through the Settings table (one row per property).</summary>
    public static class SettingsService
    {
        public const string DemoDataKey = "DemoDataOnStartup";
        private const string CacheKey = "MantapBases.SiteSettings";

        /// <summary>The current settings. They are read once per request.</summary>
        public static SiteSettings Get()
        {
            var ctx = HttpContext.Current;
            if (ctx != null)
            {
                var cached = ctx.Items[CacheKey] as SiteSettings;
                if (cached != null) return cached;
            }

            SiteSettings result = Load();
            if (ctx != null) ctx.Items[CacheKey] = result;
            return result;
        }

        private static SiteSettings Load()
        {
            var rows = new Dictionary<string, string>();
            foreach (var row in Db.Query("SELECT [Key], [Value] FROM Settings",
                         r => new KeyValuePair<string, string>(r.Str("Key"), r.StrOrEmpty("Value"))))
            {
                rows[row.Key] = row.Value;
            }

            var result = new SiteSettings();
            foreach (PropertyInfo p in typeof(SiteSettings).GetProperties())
            {
                string raw;
                if (rows.TryGetValue(p.Name, out raw)) Apply(result, p, raw);
            }
            return result;
        }

        public static void Save(SiteSettings settings)
        {
            foreach (PropertyInfo p in typeof(SiteSettings).GetProperties())
            {
                SetRaw(p.Name, Format(p.GetValue(settings, null)));
            }
            var ctx = HttpContext.Current;
            if (ctx != null) ctx.Items.Remove(CacheKey);
        }

        public static string GetRaw(string key)
        {
            object value = Db.Scalar("SELECT [Value] FROM Settings WHERE [Key] = @p0", key);
            return value == null ? null : Convert.ToString(value);
        }

        public static void SetRaw(string key, string value)
        {
            Db.Execute(@"
                IF EXISTS (SELECT 1 FROM Settings WHERE [Key] = @p0)
                    UPDATE Settings SET [Value] = @p1, UpdatedAt = SYSUTCDATETIME() WHERE [Key] = @p0
                ELSE
                    INSERT INTO Settings ([Key], [Value]) VALUES (@p0, @p1)", key, value ?? "");
        }

        // ---------- helpers ----------
        public static string Format(object value)
        {
            if (value == null) return "";
            if (value is bool) return (bool)value ? "true" : "false";
            if (value is int) return ((int)value).ToString(CultureInfo.InvariantCulture);
            return value.ToString();
        }

        private static void Apply(SiteSettings target, PropertyInfo p, string raw)
        {
            if (p.PropertyType == typeof(int))
            {
                int i;
                if (int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out i)) p.SetValue(target, i, null);
            }
            else if (p.PropertyType == typeof(bool))
            {
                bool b;
                if (bool.TryParse(raw, out b)) p.SetValue(target, b, null);
            }
            else
            {
                p.SetValue(target, raw, null);
            }
        }
    }
}
