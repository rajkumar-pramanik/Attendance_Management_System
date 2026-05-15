
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AttendanceSystem.Entities;

namespace AttendanceSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Clear();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            UserEntity userEntity = new UserEntity();
            userEntity.Username = username;
            userEntity.Password = password;

            // যদি UserBL এর নিচে লাল দাগ দেখায়, তার মানে এই ক্লাসটি সে খুঁজে পাচ্ছে না
            UserBL userBL = new UserBL();
            UserEntity loggedInUser = userBL.ValidateUser(userEntity);

            if (loggedInUser != null)
            {
                Session["UserID"] = loggedInUser.UserID;
                Session["Username"] = loggedInUser.Username;
                Session["Role"] = loggedInUser.Role;

                Response.Redirect("Dashboard.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid Username or Password!";
            }
        }
    }
} // এখানে একটি ব্র্যাকেট হবে Namespace শেষ করার জন্য