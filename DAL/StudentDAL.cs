using System;
using System.Configuration;
using MySql.Data.MySqlClient;
using AttendanceSystem.Entity;

namespace AttendanceSystem.DAL
{
    public class StudentDAL
    {
        private string connString = ConfigurationManager.ConnectionStrings["MySqlConn"].ConnectionString;

        public bool AddStudent(StudentEntity student)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                string query = @"INSERT INTO Students (RollNo, FullName, FatherName, MotherName, Gender, Email, Phone, GuardianPhone, Address, ClassSection) 
                                VALUES (@roll, @name, @fname, @mname, @gender, @email, @phone, @gphone, @address, @class)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roll", student.RollNo);
                cmd.Parameters.AddWithValue("@name", student.FullName);
                cmd.Parameters.AddWithValue("@fname", student.FatherName);
                cmd.Parameters.AddWithValue("@mname", student.MotherName);
                cmd.Parameters.AddWithValue("@gender", student.Gender);
                cmd.Parameters.AddWithValue("@email", student.Email);
                cmd.Parameters.AddWithValue("@phone", student.Phone);
                cmd.Parameters.AddWithValue("@gphone", student.GuardianPhone);
                cmd.Parameters.AddWithValue("@address", student.Address);
                cmd.Parameters.AddWithValue("@class", student.ClassSection);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public System.Data.DataTable GetFilteredStudents(string roll, string name, string className)
        {
            using (MySql.Data.MySqlClient.MySqlConnection conn = new MySql.Data.MySqlClient.MySqlConnection(connString))
            {
                string query = "SELECT RollNo, FullName, ClassSection, GuardianPhone FROM Students WHERE 1=1";

                if (!string.IsNullOrEmpty(roll)) query += " AND RollNo LIKE @roll";
                if (!string.IsNullOrEmpty(name)) query += " AND FullName LIKE @name";
                if (!string.IsNullOrEmpty(className)) query += " AND ClassSection LIKE @class";

                query += " ORDER BY RollNo ASC";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@roll", "%" + roll + "%");
                cmd.Parameters.AddWithValue("@name", "%" + name + "%");
                cmd.Parameters.AddWithValue("@class", "%" + className + "%");

                MySql.Data.MySqlClient.MySqlDataAdapter da = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}