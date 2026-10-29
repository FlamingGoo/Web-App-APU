using System;
using System.Collections.Generic;
using System.Linq;

namespace MantapBasesWebForm
{
    public partial class PupilTopicsPage : PupilPageBase
    {
        protected List<PupilTopicVm> Topics = new List<PupilTopicVm>();
        protected string Search = "";
        protected string Filter = "all";     // all | new | progress | done

        protected readonly string[][] Filters =
        {
            new[] { "all", "All" },
            new[] { "new", "Not started" },
            new[] { "progress", "In progress" },
            new[] { "done", "Completed" }
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Blocked) return;
            Master.ActiveNav = "topics";
            Master.PageHeading = "Topics";

            Search = (Request.QueryString["q"] ?? "").Trim();
            string f = Request.QueryString["filter"];
            Filter = f == "new" || f == "progress" || f == "done" ? f : "all";

            IEnumerable<PupilTopicVm> list = PupilData.LoadTopics(UserId);

            if (Search.Length > 0)
            {
                list = list.Where(t =>
                    t.Name.IndexOf(Search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    t.BadgeLabel.IndexOf(Search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    t.Description.IndexOf(Search, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (Filter != "all")
            {
                list = list.Where(t => t.Status == Filter);
            }

            Topics = list.ToList();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string q = FormValue("q").Trim();
            Go("~/PupilTopics.aspx?filter=" + Filter + "&q=" + Server.UrlEncode(q));
        }
    }
}
