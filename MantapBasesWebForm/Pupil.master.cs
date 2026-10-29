using System;
using System.Web.UI;

namespace MantapBasesWebForm
{
    public partial class PupilMaster : MasterPage
    {
        /// <summary>Which sidebar link is highlighted: dashboard, topics or feedback.</summary>
        public string ActiveNav { get; set; }

        /// <summary>The title shown in the top bar.</summary>
        public string PageHeading { get; set; }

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
