using System;
using System.Web.UI;
using RiversideGym.Legacy.Data;

namespace RiversideGym.Legacy
{
    public partial class DefaultPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            ActiveMembers.Text = Db.QueryText("SELECT COUNT(*) FROM dbo.Members WHERE IsActive = 1").Rows[0][0].ToString();
            UpcomingClasses.Text = Db.QueryText("SELECT COUNT(*) FROM dbo.Classes WHERE StartsAt >= GETDATE()").Rows[0][0].ToString();
        }
    }
}
