using System;
using AttendanceSystem.Entity;
using AttendanceSystem.BL;

namespace AttendanceSystem
{
    public partial class AddStudent : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }
        }

        protected void btnAddStudent_Click(object sender, EventArgs e)
        {
            try
            {
                StudentEntity student = new StudentEntity {
                    FullName = txtStudentName.Text.Trim(),
                    RollNo = txtRoll.Text.Trim(),
                    FatherName = txtFatherName.Text.Trim(),
                    MotherName = txtMotherName.Text.Trim(),
                    GuardianPhone = txtGuardianPhone.Text.Trim(),
                    ClassSection = txtClass.Text.Trim(),
                    Gender = ddlGender.SelectedValue,
                    Address = txtAddress.Text.Trim()
                };

                StudentBL bl = new StudentBL();
                string result = bl.AddStudent(student);

                if (result == "Success")
                {
                    lblMsg.Text = "স্টুডেন্ট সফলভাবে অ্যাড করা হয়েছে!";
                    lblMsg.CssClass = "alert alert-success d-block";
                    ClearFields();
                }
                else
                {
                    lblMsg.Text = result;
                    lblMsg.CssClass = "alert alert-danger d-block";
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "ভুল হয়েছে: " + ex.Message;
                lblMsg.CssClass = "alert alert-danger d-block";
            }
        }

        private void ClearFields()
        {
            txtStudentName.Text = txtRoll.Text = txtFatherName.Text = txtMotherName.Text = 
            txtGuardianPhone.Text = txtClass.Text = txtAddress.Text = "";
            ddlGender.SelectedIndex = 0;
        }
    }
}