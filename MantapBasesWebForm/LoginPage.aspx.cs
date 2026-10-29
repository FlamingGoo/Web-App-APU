using System;

namespace MantapBasesWebForm
{
    public partial class LoginPage : PageBase
    {
        protected string Username = "";
        protected string Role = "pupil";          // "pupil" or "staff" = admin (the tab that is selected)
        protected string ErrorMessage = "";
        protected bool ShowClosed;
        protected bool ShowRegistered;

        protected void Page_Load(object sender, EventArgs e)
        {
            ShowClosed = Request.QueryString["closed"] == "true";
            ShowRegistered = Request.QueryString["registered"] == "true";
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            Username = FormValue("Username");
            string password = FormValue("Password");
            Role = FormValue("Role") == "staff" ? "staff" : "pupil";
            bool remember = FormValue("Remember").Contains("true");

            // 1. Validate inputs
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorMessage = "Please enter your username or email and your password.";
                return;
            }

            // 2. Find the user by username or email
            AppUser user = AppUser.FindByLogin(Username.Trim());

            // 3. Verify the hashed password
            bool passwordValid = user != null && Auth.VerifyPassword(user.PasswordHash, password);

            // 4. Check the selected tab matches the account type
            bool isStaff = user != null &&
                string.Equals(user.Role, "admin", StringComparison.OrdinalIgnoreCase);
            bool roleOk = user != null && (Role == "staff" ? isStaff : !isStaff);

            if (user == null || !passwordValid || !roleOk)
            {
                ErrorMessage = "Incorrect username, password or account type.";
                return;
            }

            // 5. Sign in
            Auth.SignIn(user, remember, SettingsService.Get().SessionTimeoutMinutes);

            // 6. Role-based redirect
            if (string.Equals(user.Role, "admin", StringComparison.OrdinalIgnoreCase))
                Go("~/AdminDashboard.aspx");
            else
                Go("~/PupilDashboard.aspx");
        }
    }
}
