using System;

namespace StarBuko.Services
{
    public static class AuthenticationService
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUsername { get; set; }
        public static string CurrentFullName { get; set; }
        public static string CurrentRole { get; set; }
        public static bool IsLoggedIn { get; set; }

        public static bool IsAdministrator => !string.IsNullOrEmpty(CurrentRole) && 
            (CurrentRole.Equals("Administrator", StringComparison.OrdinalIgnoreCase) || 
             CurrentRole.Equals("Admin", StringComparison.OrdinalIgnoreCase));

        public static void Login(int userId, string username, string fullName, string role)
        {
            CurrentUserId = userId;
            CurrentUsername = username;
            CurrentFullName = fullName;
            CurrentRole = role;
            IsLoggedIn = true;
        }

        public static void Logout()
        {
            CurrentUserId = 0;
            CurrentUsername = null;
            CurrentFullName = null;
            CurrentRole = null;
            IsLoggedIn = false;
        }
    }
}