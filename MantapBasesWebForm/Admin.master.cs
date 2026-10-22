using System;
using System.Web.UI;

namespace MantapBasesWebForm
{
    public partial class AdminMaster : MasterPage
    {
        /// <summary>Which sidebar link is highlighted: dashboard, topics, questions or settings.</summary>
        public string ActiveNav { get; set; }

        /// <summary>The title shown in the standard top bar.</summary>
        public string PageHeading { get; set; }

        /// <summary>Set to true when the page draws its own top bar (the dashboard does).</summary>
        public bool CustomTopbar { get; set; }

        protected SiteSettings SiteInfo
        {
            get { return SettingsService.Get(); }
        }

        protected string CurrentName
        {
            get { return string.IsNullOrEmpty(Auth.CurrentName) ? "Administrator" : Auth.CurrentName; }
        }

        protected string CurrentInitials
        {
            get { return Util.Initials(CurrentName, "A"); }
        }

        protected string NavClass(string key)
        {
            return ActiveNav == key ? "nav-item active" : "nav-item";
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            phDefaultTopbar.Visible = !CustomTopbar;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Auth.SignOut();
            Response.Redirect("~/Default.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
