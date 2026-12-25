using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using RiversideGym.Legacy.Data;

namespace RiversideGym.Legacy
{
    public partial class ClassesPage : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (ModuleRouting.IsOnModern("classes"))
            {
                Response.Redirect(ModuleRouting.ModernUrl("classes"), false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                BindAll();
            }
        }

        protected void BookButton_Click(object sender, EventArgs e)
        {
            try
            {
                Db.Execute("dbo.usp_Booking_Create",
                    new SqlParameter("@ClassId", int.Parse(ClassList.SelectedValue)),
                    new SqlParameter("@MemberId", int.Parse(MemberList.SelectedValue)));

                Message.CssClass = "message";
                Message.Text = "Booked.";
            }
            catch (SqlException ex) when (ex.Number >= 50001 && ex.Number <= 50003)
            {
                // Business-rule errors raised by the stored procedure with THROW.
                Message.CssClass = "error";
                Message.Text = Server.HtmlEncode(ex.Message);
            }

            BindGrid();
        }

        private void BindAll()
        {
            BindGrid();

            var members = Db.QueryText(
                "SELECT MemberId, LastName + ', ' + FirstName AS DisplayName FROM dbo.Members WHERE IsActive = 1 ORDER BY LastName, FirstName");
            MemberList.DataSource = members;
            MemberList.DataBind();
        }

        private void BindGrid()
        {
            DataTable classes = Db.Query("dbo.usp_Class_ListUpcoming");
            ClassesGrid.DataSource = classes;
            ClassesGrid.DataBind();

            ClassList.DataSource = classes;
            ClassList.DataBind();
        }
    }
}
