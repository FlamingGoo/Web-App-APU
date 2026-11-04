using System;
using System.Web.UI;

namespace MantapBasesWebForm
{
    /// <summary>Layout for every pupil page (same look as Admin.master).</summary>
    public partial class PupilMaster : MasterPage
    {
        /// <summary>Which sidebar link is highlighted: dashboard, topics, quiz, progress or profile.</summary>
        public string ActiveNav { get; set; }

        /// <summary>The title shown in the top bar.</summary>
        public string PageHeading { get; set; }

        private AppUser _user;
        private bool _userLoaded;

        protected SiteSettings SiteInfo
        {
            get { return SettingsService.Get(); }
        }

        private AppUser CurrentUser
        {
            get
            {
                if (!_userLoaded)
                {
                    _userLoaded = true;
                    int id = Auth.CurrentUserId;
                    _user = id > 0 ? AppUser.FindById(id) : null;
                }
                return _user;
            }
        }

        protected string CurrentName
        {
            get { return string.IsNullOrEmpty(Auth.CurrentName) ? "Pupil" : Auth.CurrentName; }
        }

        protected string CurrentInitials
        {
            get { return Util.Initials(CurrentName, "P"); }
        }

        /// <summary>The pupil's class (stored in the School column), e.g. "4 Amanah".</summary>
        protected string CurrentClass
        {
            get
            {
                AppUser u = CurrentUser;
                return u == null || string.IsNullOrWhiteSpace(u.School) ? "Pupil" : u.School;
            }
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
