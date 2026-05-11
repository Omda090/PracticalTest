using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Domain.Security
{
    public static class Permissions
    {

        public const string Users_Manage = "Users.Manage";
        public const string Roles_Manage = "Roles.Manage";

        // Users / Roles
        public const string Users_View = "Users.View";
        public const string Users_Create = "Users.Create";
        public const string Users_Edit = "Users.Edit";
        public const string Users_Delete = "Users.Delete";

        public const string Roles_View = "Roles.View";
        public const string Roles_AssignPermissions = "Roles.AssignPermissions";


        public static readonly string[] All =
        {
            Users_Manage, Roles_Manage ,

            Users_View, Users_Create, Users_Edit, Users_Delete,
            Roles_View, Roles_AssignPermissions,

        };
    }
}
