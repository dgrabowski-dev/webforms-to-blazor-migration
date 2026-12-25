using System;
using System.Collections.Generic;
using System.Web.UI;
using RiversideGym.Legacy.Data;

namespace RiversideGym.Legacy
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            NavRepeater.DataSource = BuildNavigation();
            NavRepeater.DataBind();
        }

        // Modules that have moved to the modern app link straight there (marked with an arrow).
        private static IEnumerable<NavItem> BuildNavigation()
        {
            yield return new NavItem("Home", "Default.aspx", "");
            yield return Module("Members", "members", "Members.aspx", "members");
            yield return Module("Classes", "classes", "Classes.aspx", "classes");
        }

        private static NavItem Module(string title, string moduleKey, string legacyPage, string modernPath)
        {
            return ModuleRouting.IsOnModern(moduleKey)
                ? new NavItem(title, ModuleRouting.ModernUrl(modernPath), "modern")
                : new NavItem(title, legacyPage, "");
        }

        public class NavItem
        {
            public NavItem(string title, string url, string cssClass)
            {
                Title = title;
                Url = url;
                CssClass = cssClass;
            }

            public string Title { get; private set; }
            public string Url { get; private set; }
            public string CssClass { get; private set; }
        }
    }
}
