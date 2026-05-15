using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using AttendanceSystem.Entity; // আপনার Entity ফোল্ডারের নাম
using AttendanceSystem.BL;     // আপনার Business Logic ফোল্ডারের নাম

namespace AttendanceSystem
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // প্রথমবার পেজ লোড হলে কোনো মেসেজ থাকলে তা ক্লিয়ার করে দেওয়া
                lblMessage.Text = "";
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // ১. ইউজার থেকে ডেটা সংগ্রহ করা
                UserEntity newUser = new UserEntity();
                newUser.FullName = txtFullName.Text.Trim();
                newUser.Username = txtUsername.Text.Trim();
                newUser.Email = txtEmail.Text.Trim();
                newUser.PhoneNumber = txtPhone.Text.Trim();

                // Gender ড্রপডাউন বা রেডিও বাটন থেকে নেওয়া
                newUser.Gender = rblGender.SelectedValue;

                // Date of Birth (স্ট্রিং থেকে DateTime এ কনভার্ট)
                if (!string.IsNullOrEmpty(txtDOB.Text))
                {
                    newUser.DateOfBirth = Convert.ToDateTime(txtDOB.Text);
                }

                newUser.Password = txtPassword.Text.Trim();
                newUser.Role = "Admin"; // ডিফল্টভাবে অ্যাডমিন হিসেবে সেভ হচ্ছে

                // ২. Business Logic Layer (BL) কল করা
                UserBL userBL = new UserBL();
                string result = userBL.RegisterUser(newUser);

                // ৩. রেজাল্ট চেক করা
                if (result == "Success")
                {
                    // রেজিস্ট্রেশন সফল হলে লগইন পেজে পাঠিয়ে দেওয়া
                    // আপনি চাইলে একটি সাকসেস মেসেজও দেখাতে পারেন
                    Response.Redirect("Login.aspx?msg=RegistrationSuccessful");
                }
                else
                {
                    // কোনো ভুল থাকলে এরর মেসেজ দেখানো
                    lblMessage.Text = result;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.CssClass = "alert alert-danger d-block";
                }
            }
            catch (Exception ex)
            {
                // টেকনিক্যাল কোনো সমস্যা হলে
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}