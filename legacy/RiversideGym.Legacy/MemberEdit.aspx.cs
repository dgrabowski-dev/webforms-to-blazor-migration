using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using RiversideGym.Legacy.Data;

namespace RiversideGym.Legacy
{
    public partial class MemberEditPage : Page
    {
        // DELIBERATE LEGACY DEFECT, reproduced for this case study (see README, "Legacy defects kept on purpose").
        // The id of the member being edited is kept in Session, and Session is shared by every tab in the
        // browser. Open member A in one tab and member B in another, then save the first tab: member B is
        // overwritten with member A's details, and nobody is told. The modern app takes the id from the
        // route instead, so each tab carries its own state.
        private const string EditingMemberIdKey = "EditingMemberId";

        protected void Page_Load(object sender, EventArgs e)
        {
            int id;
            var hasId = int.TryParse(Request.QueryString["id"], out id);

            if (ModuleRouting.IsOnModern("members"))
            {
                Response.Redirect(ModuleRouting.ModernUrl(hasId ? "members/" + id : "members/new"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (IsPostBack)
            {
                return;
            }

            if (!hasId)
            {
                Session[EditingMemberIdKey] = null;
                return;
            }

            Session[EditingMemberIdKey] = id;
            var table = Db.Query("dbo.usp_Member_Get", new SqlParameter("@MemberId", id));
            if (table.Rows.Count == 0)
            {
                Response.Redirect("Members.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            var row = table.Rows[0];
            Heading.Text = "Edit member";
            FirstName.Text = (string)row["FirstName"];
            LastName.Text = (string)row["LastName"];
            Email.Text = (string)row["Email"];
            Phone.Text = row["Phone"] as string;
            MembershipType.SelectedValue = (string)row["MembershipType"];
            IsActive.Checked = (bool)row["IsActive"];
        }

        protected void SaveButton_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            // Reads whichever member this browser session opened most recently, not the one on this page.
            var memberId = Session[EditingMemberIdKey] as int?;

            Db.Scalar("dbo.usp_Member_Save",
                new SqlParameter("@MemberId", SqlDbType.Int) { Value = (object)memberId ?? DBNull.Value },
                new SqlParameter("@FirstName", FirstName.Text.Trim()),
                new SqlParameter("@LastName", LastName.Text.Trim()),
                new SqlParameter("@Email", Email.Text.Trim()),
                new SqlParameter("@Phone", SqlDbType.NVarChar, 30) { Value = string.IsNullOrWhiteSpace(Phone.Text) ? (object)DBNull.Value : Phone.Text.Trim() },
                new SqlParameter("@MembershipType", MembershipType.SelectedValue),
                new SqlParameter("@IsActive", IsActive.Checked));

            Session[EditingMemberIdKey] = null;
            Response.Redirect("Members.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
