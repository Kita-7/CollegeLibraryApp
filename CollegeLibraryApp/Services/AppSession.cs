using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CollegeLibraryApp.Models;

namespace CollegeLibraryApp.Services
{
    public static class AppSession
    {
        public class SessionUser
        {
            public int UserId { get; set; }
            public string FullName { get; set; }
            public string RoleName { get; set; }
        }

        public static SessionUser CurrentUser { get; private set; }

        public static bool IsSignedIn => CurrentUser != null;

        public static void SignIn(int userId, string fullName, string roleName)
        {
            CurrentUser = new SessionUser
            {
                UserId = userId,
                FullName = fullName,
                RoleName = roleName
            };
        }

        public static void SignOut() => CurrentUser = null;

        public static string DisplayName => IsSignedIn ? CurrentUser.FullName : "—";
        public static string RoleName => IsSignedIn ? CurrentUser.RoleName : "—";

        public static bool IsStudent => IsSignedIn && RoleName == "Студент";
        public static bool IsLibrarian => IsSignedIn && RoleName == "Библиотекарь";
    }
}