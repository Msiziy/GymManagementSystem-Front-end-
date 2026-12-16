
using System;

namespace Gym_Management_System
{
    public static class UserSession
    {
        public static string FirstName { get; set; }

        public static string LastName { get; set; }

        public static string Email { get; set; }

        public static string Role { get; set; }

        public static string StaffID { get; set; }

        public static string MemberID { get; set; }

        public static string Password { get; set; }

        public static void Clear()
        {
            FirstName = null;
            LastName = null;
            Email = null;
            Role = null;
            StaffID = null;
            MemberID = null;
            Password = null;
        }
    }
}
