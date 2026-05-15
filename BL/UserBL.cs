using AttendanceSystem.DAL;    // আপনার প্রজেক্টের সঠিক নেমস্পেস দিন// আপনার প্রজেক্টের সঠিক নেমস্পেস দিন
using AttendanceSystem.Entity;
using System;
namespace AttendanceSystem.BL
{
    public class UserBL
    {
        private UserDAL _userDAL = new UserDAL();

        // ১. লগইন ভ্যালিডেশন মেথড (আগেরটি)
        public UserEntity ValidateUser(UserEntity user)
        {
            // বেসিক চেক: ইউজারনেম বা পাসওয়ার্ড খালি কি না
            if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
            {
                return null;
            }

            // DAL লেয়ার থেকে ডাটা চেক করে আনা
            return _userDAL.GetUserByLogin(user);
        }

        // ২. রেজিস্ট্রেশন মেথড (নতুন যোগ করা হয়েছে)
        public string RegisterUser(UserEntity user)
        {
            // ভ্যালিডেশন চেক
            if (string.IsNullOrEmpty(user.FullName)) return "Full Name is required!";
            if (string.IsNullOrEmpty(user.Username)) return "Username is required!";
            if (string.IsNullOrEmpty(user.Email)) return "Email is required!";
            if (string.IsNullOrEmpty(user.Password)) return "Password is required!";

            // পাসওয়ার্ডের দৈর্ঘ্য চেক করার লজিকও এখানে দিতে পারেন
            if (user.Password.Length < 6)
            {
                return "Password must be at least 6 characters long!";
            }

            // DAL লেয়ার কল করে ডাটাবেসে সেভ করা
            bool isSaved = _userDAL.SaveUser(user);

            if (isSaved)
            {
                return "Success";
            }
            else
            {
                return "Registration failed. Please try again.";
            }
        }
    }
}