using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Linq;
using AccessControlLibrary.Enums;

namespace AccessControlLibrary.Models
{
    public class User
    {
        public string Username { get; }

        private readonly List<Role> _roles = new();

        public IEnumerable<Role> Roles => _roles;

        public User(string username)
        {
            Username = username;
        }

        public void AddRole(Role role)
        {
            _roles.Add(role);
        }

        public PermissionFlags GetEffectivePermissions()
        {
            return _roles.Aggregate(
                PermissionFlags.None,
                (current, role) => current | role.Permissions);
        }
    }
}