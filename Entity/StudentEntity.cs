using System;

namespace AttendanceSystem.Entity
{
    public class StudentEntity
    {
        public int StudentID { get; set; }
        public string RollNo { get; set; }
        public string FullName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public string Gender { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string GuardianPhone { get; set; }
        public string Address { get; set; }
        public string ClassSection { get; set; }
    }
}