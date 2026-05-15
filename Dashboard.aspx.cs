using System;
using System.Web.UI;
using AttendanceSystem.BL;
using AttendanceSystem.Entity;

namespace AttendanceSystem
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // সিকিউরিটি চেক: লগইন না থাকলে Login.aspx এ ফেরত পাঠানো
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadStats();
                BindStudentGrid(); // প্রথমে সব স্টুডেন্ট দেখাবে
            }
        }

        private void LoadStats()
        {
            // এখানে আপাতত স্ট্যাটিক ডাটা দিচ্ছি, 
            // আপনি যখন Student এবং Attendance টেবিল বানাবেন, তখন DAL থেকে আসল সংখ্যা আনবেন।
            lblTotalStudents.Text = "150";
            lblPresentToday.Text = "135";
            lblAbsentToday.Text = "15";

            // মাস্টার পেজে ইউজারের নাম দেখানো
            if (Session["FullName"] != null)
            {
                var lblUser = (System.Web.UI.WebControls.Label)Master.FindControl("lblUser");
                if (lblUser != null) lblUser.Text = Session["FullName"].ToString();
            }
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            BindStudentGrid(); // ফিল্টার বাটনে ক্লিক করলে সার্চ অনুযায়ী ডাটা আসবে
        }

        private void BindStudentGrid()
        {
            string roll = txtSearchRoll.Text.Trim();
            string name = txtSearchName.Text.Trim();
            string className = txtSearchClass.Text.Trim();

            // StudentDAL থেকে ডাটা আনা
            AttendanceSystem.DAL.StudentDAL dal = new AttendanceSystem.DAL.StudentDAL();

            // আমরা একটি নতুন মেথড কল করব যা ফিল্টার সাপোর্ট করে
            System.Data.DataTable dt = dal.GetFilteredStudents(roll, name, className);

            gvDashboardStudents.DataSource = dt;
            gvDashboardStudents.DataBind();
        }

    }
}