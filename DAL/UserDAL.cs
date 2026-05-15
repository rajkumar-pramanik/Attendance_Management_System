using AttendanceSystem.Entity;
using MySql.Data.MySqlClient; // MySQL লাইব্রেরি নিশ্চিত করুন
using System;
using System.Configuration;
namespace AttendanceSystem.DAL
{
    public class UserDAL
    {
        // Web.config থেকে কানেকশন স্ট্রিং নেওয়া
        private string connString = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        // ১. লগইন কুয়েরি (আগের মেথড)
        public UserEntity GetUserByLogin(UserEntity loginData)
        {
            UserEntity user = null;

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                // ইউজারনেম এবং পাসওয়ার্ড দিয়ে চেক করা
                string query = "SELECT * FROM Users WHERE Username = @user AND Password = @pass";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", loginData.Username);
                cmd.Parameters.AddWithValue("@pass", loginData.Password);

                conn.Open();
                using (MySqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        user = new UserEntity();
                        user.UserID = Convert.ToInt32(dr["UserID"]);
                        user.Username = dr["Username"].ToString();
                        user.FullName = dr["FullName"].ToString();
                        user.Role = dr["Role"].ToString();
                    }
                }
            }
            return user;
        }

        // ২. রেজিস্ট্রেশন কুয়েরি (নতুন যোগ করা হয়েছে)
        public bool SaveUser(UserEntity user)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                // সব নতুন ফিল্ডসহ ইনসার্ট কুয়েরি
                string query = @"INSERT INTO Users (FullName, Username, Gender, DOB, Email, Phone, Password, Role) 
                                VALUES (@name, @user, @gender, @dob, @email, @phone, @pass, 'Admin')";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                // প্যারামিটারগুলো সঠিকভাবে ম্যাপ করা
                cmd.Parameters.AddWithValue("@name", user.FullName);
                cmd.Parameters.AddWithValue("@user", user.Username);
                cmd.Parameters.AddWithValue("@gender", user.Gender);
                cmd.Parameters.AddWithValue("@dob", user.DateOfBirth);
                cmd.Parameters.AddWithValue("@email", user.Email);
                cmd.Parameters.AddWithValue("@phone", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@pass", user.Password);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();

                // যদি অন্তত একটি রো ইনসার্ট হয়, তবে ট্রু (true) রিটার্ন করবে
                return rowsAffected > 0;
            }
        }
    }
}