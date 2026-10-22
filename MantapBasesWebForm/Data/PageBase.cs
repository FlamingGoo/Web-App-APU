using System;
using System.Web;
using System.Web.UI;

namespace MantapBasesWebForm
{
    /// <summary>Shared helpers for every page in the site.</summary>
    public class PageBase : Page
    {
        private bool _redirecting;

        /// <summary>One-time messages left by the previous request (see Flash).</summary>
        protected string FlashSuccess { get; private set; }
        protected string FlashError { get; private set; }

        protected void LoadFlash()
        {
            FlashSuccess = Flash.Take("Success");
            FlashError = Flash.Take("Error");
        }

        /// <summary>Redirects without ending the thread; the rest of the page is not rendered.</summary>
        protected void Go(string url)
        {
            _redirecting = true;
            Response.Redirect(url, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (!_redirecting) base.Render(writer);
        }

        protected void NoCache()
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
        }

        // ---------- small helpers used inside the .aspx markup ----------
        protected static string Checked(bool value) { return value ? "checked=\"checked\"" : ""; }
        protected static string SelectedIf(bool value) { return value ? "selected=\"selected\"" : ""; }
        protected static string HiddenIf(bool value) { return value ? "hidden=\"hidden\"" : ""; }

        protected static string FormValue(string name)
        {
            return HttpContext.Current.Request.Form[name] ?? "";
        }
    }
}
