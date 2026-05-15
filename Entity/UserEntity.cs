using System;

namespace AttendanceSystem.Entities
{
    public class UserEntity
    {
        // ডেটাবেসের কলাম অনুযায়ী প্রোপার্টিজ
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}