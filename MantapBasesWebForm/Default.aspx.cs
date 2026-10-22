using System;

namespace MantapBasesWebForm
{
    public partial class DefaultPage : PageBase
    {
        protected string UserName { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool signedIn = Auth.IsSignedIn;
            bool admin = Auth.IsAdmin;
            UserName = Auth.CurrentName;

            phSignedIn.Visible = signedIn;
            phAdminLink.Visible = admin;
            phGuest.Visible = !signedIn;

            phHeroSignedIn.Visible = signedIn;
            phHeroAdmin.Visible = admin;
            phHeroGuest.Visible = !signedIn;

            phCta.Visible = !signedIn;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Auth.SignOut();
            Go("~/Default.aspx");
        }
    }
}
