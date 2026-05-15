using System;

namespace AttendanceSystem.Entity
{
    public class UserEntity
    {
        // ১. প্রাইমারি কি (Primary Key)
        public int UserID { get; set; }

        // ২. বেসিক ইনফরমেশন
        public string FullName { get; set; }
        public string Username { get; set; }

        // ৩. নতুন যোগ করা ব্যক্তিগত তথ্য
        public string Gender { get; set; } = string.Empty;    
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // ৪. সিকিউরিটি এবং রোল
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // যেমন: Admin বা Teacher

        // ৫. মেটাডেটা (কবে তৈরি হয়েছে)
        public DateTime CreatedAt { get; set; }
    }
}