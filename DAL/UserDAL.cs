using AttendanceSystem.Entities;
using MySql.Data.MySqlClient; // MySQL লাইব্রেরি
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class UserDAL
{
    private string connString = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

    public UserEntity GetUserByLogin(UserEntity loginData)
    {
        UserEntity user = null;

        using (MySqlConnection conn = new MySqlConnection(connString))
        {
            // পাসওয়ার্ড সরাসরি চেক করা হচ্ছে (সহজ রাখার জন্য)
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
                    user.Role = dr["Role"].ToString();
                    user.FullName = dr["FullName"].ToString();
                }
            }
        }
        return user;
    }
}