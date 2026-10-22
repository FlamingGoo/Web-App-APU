using System;
using System.Security.Principal;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;

namespace MantapBasesWebForm
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            // Create the MantapBases database, tables and starter data if they are missing
            DatabaseInitializer.Initialize();
        }

        // Reads the role stored in the Forms Authentication ticket so that
        // <authorization> rules in Web.config and User.IsInRole("admin") work.
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            var identity = Context.User == null ? null : Context.User.Identity as FormsIdentity;
            if (identity == null || !identity.IsAuthenticated) return;

            string[] parts = (identity.Ticket.UserData ?? "").Split('|');
            string role = parts.Length > 1 ? parts[1] : "pupil";
            Context.User = new GenericPrincipal(identity, new[] { role });
        }
    }
}
