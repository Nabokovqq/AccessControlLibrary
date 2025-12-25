using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Linq;
using AccessControlLibrary.Enums;
using AccessControlLibrary.Models;

namespace AccessControlLibrary.ACL
{
    public class Acl
    {
        private readonly List<AclEntry> _entries = new();

        public void AddEntry(AclEntry entry)
        {
            _entries.Add(entry);
        }

        public PermissionFlags GetPermissions(User user)
        {
            PermissionFlags result = PermissionFlags.None;

            // Права пользователя
            result |= _entries
                .Where(e => e.Subject == user.Username)
                .Aggregate(
                    PermissionFlags.None,
                    (current, e) => current | e.Permissions);

            // Права ролей пользователя
            foreach (var role in user.Roles)
            {
                result |= _entries
                    .Where(e => e.Subject == role.Name)
                    .Aggregate(
                        PermissionFlags.None,
                        (current, e) => current | e.Permissions);
            }

            return result;
        }
    }
}