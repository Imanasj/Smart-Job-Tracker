using System;

namespace SmartJobTracker
{
    public class User
    {
        public int    UserId       { get; set; }
        public string FullName     { get; set; }
        public string Email        { get; set; }
        public string PasswordHash { get; set; }
        public int    RoleId       { get; set; }
        public string RoleName     { get; set; }

        public User() { }

        public User(int id, string fullName, string email, string passwordHash)
        {
            UserId       = id;
            FullName     = fullName;
            Email        = email;
            PasswordHash = passwordHash;
        }

        public User(int id, string fullName, string email, string passwordHash, int roleId, string roleName)
        {
            UserId       = id;
            FullName     = fullName;
            Email        = email;
            PasswordHash = passwordHash;
            RoleId       = roleId;
            RoleName     = roleName;
        }

        /// <summary>True when this account holds the Admin role (RoleName == "Admin").</summary>
        public bool IsAdmin()
        {
            return !string.IsNullOrEmpty(RoleName) && RoleName.Equals("Admin", StringComparison.OrdinalIgnoreCase);
        }

        public string GetFirstName()
        {
            if (string.IsNullOrWhiteSpace(FullName)) return "User";
            return FullName.Trim().Split(' ')[0];
        }

        public override string ToString()
        {
            return FullName + " <" + Email + ">";
        }
    }
}
