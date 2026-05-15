using AttendanceSystem.Entities;

public class UserBL
{
    private UserDAL _userDAL = new UserDAL();

    public UserEntity ValidateUser(UserEntity user)
    {
        // বেসিক ভ্যালিডেশন
        if (string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
        {
            return null;
        }

        // DL থেকে ডেটা নিয়ে আসা
        return _userDAL.GetUserByLogin(user);
    }
}