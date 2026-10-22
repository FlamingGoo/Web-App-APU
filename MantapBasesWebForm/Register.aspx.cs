using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace MantapBasesWebForm
{
    public partial class RegisterPage : PageBase
    {
        protected string FullName = "";
        protected string Username = "";
        protected string Email = "";
        protected string School = "";
        protected string Role = "pupil";
        protected string ErrorMessage = "";
        protected int MinPasswordLength = 8;

        protected void Page_Load(object sender, EventArgs e)
        {
            SiteSettings site = SettingsService.Get();
            MinPasswordLength = site.MinPasswordLength;

            if (!site.AllowRegistration)
                Go("~/LoginPage.aspx?closed=true");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            SiteSettings site = SettingsService.Get();
            if (!site.AllowRegistration)
            {
                Go("~/LoginPage.aspx?closed=true");
                return;
            }

            FullName = FormValue("FullName").Trim();
            Username = FormValue("Username").Trim();
            Email = FormValue("Email").Trim();
            School = FormValue("School").Trim();
            string password = FormValue("Password");
            string confirm = FormValue("ConfirmPassword");
            bool acceptTerms = FormValue("AcceptTerms").Contains("true");

            // Only students can self-register. Admin accounts are never created here.
            Role = "pupil";

            // ---- Server-side validation ----
            if (FullName.Length < 2 || FullName.Length > 100)
            {
                ErrorMessage = "Please enter your full name.";
                return;
            }
            if (!Regex.IsMatch(Username, @"^[A-Za-z0-9_.]{3,30}$"))
            {
                ErrorMessage = "Username must be 3-30 characters (letters, numbers, underscore or dot).";
                return;
            }
            if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") || Email.Length > 100)
            {
                ErrorMessage = "Please enter a valid email address.";
                return;
            }
            if (!string.IsNullOrEmpty(site.AllowedEmailDomain) &&
                !Email.EndsWith("@" + site.AllowedEmailDomain, StringComparison.OrdinalIgnoreCase))
            {
                ErrorMessage = "Please register with your @" + site.AllowedEmailDomain + " email address.";
                return;
            }
            if (School.Length < 2 || School.Length > 150)
            {
                ErrorMessage = "Please enter your school and class.";
                return;
            }
            if (password.Length < site.MinPasswordLength)
            {
                ErrorMessage = "Password must be at least " + site.MinPasswordLength + " characters.";
                return;
            }
            if (password != confirm)
            {
                ErrorMessage = "Passwords do not match.";
                return;
            }
            if (!acceptTerms)
            {
                ErrorMessage = "You must accept the Terms of Service and Privacy Policy.";
                return;
            }

            try
            {
                // ---- Check for duplicates ----
                int exists = Db.Count("SELECT COUNT(*) FROM Users WHERE Username = @p0 OR Email = @p1", Username, Email);
                if (exists > 0)
                {
                    ErrorMessage = "That username or email is already registered.";
                    return;
                }

                // ---- Insert the new user (the password is hashed) ----
                Db.Execute(
                    @"INSERT INTO Users (Username, Email, FullName, School, PasswordHash, Role)
                      VALUES (@p0, @p1, @p2, @p3, @p4, @p5)",
                    Username, Email, FullName, School, Auth.HashPassword(password), Role);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    ErrorMessage = "That username or email is already registered.";
                    return;
                }
                throw;
            }

            Go("~/LoginPage.aspx?registered=true");
        }
    }
}
