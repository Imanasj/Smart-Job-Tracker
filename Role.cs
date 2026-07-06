using System;

namespace SmartJobTracker
{
    /// <summary>
    /// Represents a row in the Roles lookup table (NEW in Deliverable III).
    /// One role can be shared by many users (1:M Roles -> Users).
    /// </summary>
    public class Role
    {
        public int    RoleId   { get; set; }
        public string RoleName { get; set; }

        public Role() { }

        public Role(int roleId, string roleName)
        {
            RoleId   = roleId;
            RoleName = roleName;
        }

        public override string ToString()
        {
            return RoleName;
        }
    }
}
