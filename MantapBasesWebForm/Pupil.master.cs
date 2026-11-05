using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace MantapBasesWebForm
{
    public partial class PupilMaster : MasterPage
    {
        /// <summary>Which sidebar link is highlighted: dashboard, topics or feedback.</summary>
        public string ActiveNav { get; set; }

        /// <summary>The title shown in the top bar.</summary>
        public string PageHeading { get; set; }

        private AppUser profileUser;
        private bool profileLoaded;
        protected string ProfileTab { get; private set; }
        protected string ProfileError { get; private set; }
        protected string ProfileMessage { get; private set; }
        protected string EditName { get; private set; }
        protected string EditEmail { get; private set; }
        protected string EditSchool { get; private set; }

        private string ProfileTokenKey { get { return "PupilProfileToken:" + Auth.CurrentUserId; } }
        protected string ProfileToken
        {
            get
            {
                var token = Session[ProfileTokenKey] as string;
                if (token == null)
                {
                    token = Guid.NewGuid().ToString("N");
                    Session[ProfileTokenKey] = token;
                }
                return token;
            }
        }

        protected AppUser ProfileUser
        {
            get
            {
                if (!profileLoaded)
                {
                    profileLoaded = true;
                    if (Auth.IsSignedIn && !Auth.IsAdmin)
                    {
                        var user = AppUser.FindById(Auth.CurrentUserId);
                        if (user != null && user.Role == "pupil") profileUser = user;
                    }
                }
                return profileUser;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            var user = ProfileUser;
            if (user == null) return;

            EditName = user.FullName;
            EditEmail = user.Email;
            EditSchool = user.School;
            if (Request.HttpMethod == "GET")
            {
                ProfileMessage = Flash.Take("PupilProfileMessage");
                ProfileTab = Flash.Take("PupilProfileTab");
                return;
            }

            string action = Request.Form["PupilAccountAction"];
            if (action != "profile" && action != "security") return;
            ProfileTab = action;
            if (!string.Equals(Request.Form["PupilProfileToken"], ProfileToken, StringComparison.Ordinal))
            {
                ProfileError = "This form has expired. Please try again.";
                return;
            }

            ProfileError = action == "profile" ? SaveProfile(user) : ChangePassword(user);
            if (ProfileError != null) return;
            Flash.Set("PupilProfileMessage", action == "profile" ? "Profile updated successfully." : "Password changed successfully.");
            Flash.Set("PupilProfileTab", action);
            Response.Redirect(ResolveUrl(Page.AppRelativeVirtualPath) + Request.Url.Query, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private string SaveProfile(AppUser user)
        {
            EditName = (Request.Form["EditFullName"] ?? "").Trim();
            EditEmail = (Request.Form["EditEmail"] ?? "").Trim();
            EditSchool = (Request.Form["EditSchool"] ?? "").Trim();
            if (EditName.Length < 2 || EditName.Length > 100) return "Enter a full name between 2 and 100 characters.";
            if (EditEmail.Length > 100 || !Regex.IsMatch(EditEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return "Enter a valid email address.";
            if (EditSchool.Length < 2 || EditSchool.Length > 150) return "Enter your school or class.";
            var domain = SiteInfo.AllowedEmailDomain;
            if (!string.Equals(EditEmail, user.Email, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrEmpty(domain) && !EditEmail.EndsWith("@" + domain, StringComparison.OrdinalIgnoreCase))
                return "Use your @" + domain + " email address.";
            try
            {
                Db.Execute("UPDATE Users SET FullName=@p0, Email=@p1, School=@p2 WHERE Id=@p3 AND Role='pupil'",
                    EditName, EditEmail, EditSchool, user.Id);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return "That email is already used by another account.";
            }
            user.FullName = EditName;
            Auth.Reissue(user);
            return null;
        }

        private string ChangePassword(AppUser user)
        {
            string current = Request.Form["CurrentPassword"] ?? "";
            string next = Request.Form["NewPassword"] ?? "";
            if (!Auth.VerifyPassword(user.PasswordHash, current)) return "Your current password is incorrect.";
            if (next.Length < SiteInfo.MinPasswordLength)
                return "New password must be at least " + SiteInfo.MinPasswordLength + " characters.";
            if (next != Request.Form["ConfirmNewPassword"]) return "New passwords do not match.";
            if (next == current) return "Choose a password different from your current password.";
            int updated = Db.Execute("UPDATE Users SET PasswordHash=@p0 WHERE Id=@p1 AND Role='pupil' AND PasswordHash=@p2",
                Auth.HashPassword(next), user.Id, user.PasswordHash);
            return updated == 1 ? null : "Your password changed in another request. Please try again.";
        }

        protected SiteSettings SiteInfo
        {
            get { return SettingsService.Get(); }
        }

        protected string CurrentName
        {
            get { return string.IsNullOrEmpty(Auth.CurrentName) ? "Pupil" : Auth.CurrentName; }
        }

        protected string CurrentInitials
        {
            get { return Util.Initials(CurrentName, "P"); }
        }

        protected string NavClass(string key)
        {
            return ActiveNav == key ? "nav-item active" : "nav-item";
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Auth.SignOut();
            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
