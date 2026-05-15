using System;
using AttendanceSystem.Entity;
using AttendanceSystem.DAL;

namespace AttendanceSystem.BL
{
    public class StudentBL
    {
        private StudentDAL _studentDAL = new StudentDAL();

        public string AddStudent(StudentEntity student)
        {
            // ১. ভ্যালিডেশন চেক (লজিক)
            if (string.IsNullOrEmpty(student.FullName))
                return "Student Name is required!";

            if (string.IsNullOrEmpty(student.RollNo))
                return "Roll Number is required!";

            if (string.IsNullOrEmpty(student.GuardianPhone))
                return "Guardian's Phone Number is required for emergency!";

            // ২. DAL লেয়ার কল করে ডাটাবেসে পাঠানো
            bool isSaved = _studentDAL.AddStudent(student);

            if (isSaved)
            {
                return "Success";
            }
            else
            {
                return "Could not save student. Please check database connection.";
            }
        }
    }
}