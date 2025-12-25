using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AccessControlLibrary.Enums;

namespace AccessControlLibrary.Models
{
    public class Role
    {
        public string Name { get; }
        public PermissionFlags Permissions { get; }

        public Role(string name, PermissionFlags permissions)
        {
            Name = name;
            Permissions = permissions;
        }

        public bool HasPermission(PermissionFlags permission)
        {
            return (Permissions & permission) == permission;
        }
    }
}