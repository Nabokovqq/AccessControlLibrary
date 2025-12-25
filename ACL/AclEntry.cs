using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AccessControlLibrary.Enums;

namespace AccessControlLibrary.ACL
{
    public class AclEntry
    {
        public string Subject { get; }
        public PermissionFlags Permissions { get; }

        public AclEntry(string subject, PermissionFlags permissions)
        {
            Subject = subject;
            Permissions = permissions;
        }
    }
}