using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using RiversideGym.Legacy.Data;

namespace RiversideGym.Legacy
{
    public partial class MembersPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Once the Members module is cut over, old bookmarks land on the new app.
            if (ModuleRouting.IsOnModern("members"))
            {
                Response.Redirect(ModuleRouting.ModernUrl("members"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                Bind(null);
            }
        }

        protected void SearchButton_Click(object sender, EventArgs e)
        {
            Bind(SearchBox.Text.Trim());
        }

        private void Bind(string term)
        {
            var value = string.IsNullOrEmpty(term) ? (object)DBNull.Value : term;
            MembersGrid.DataSource = Db.Query("dbo.usp_Member_Search", new SqlParameter("@Term", SqlDbType.NVarChar, 100) { Value = value });
            MembersGrid.DataBind();
        }
    }
}
