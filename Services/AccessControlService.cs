using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AccessControlLibrary.Enums;
using AccessControlLibrary.Models;
using AccessControlLibrary.ACL;

namespace AccessControlLibrary.Services
{
    public class AccessControlService
    {
        public bool HasAccess(
            User user,
            Resource resource,
            PermissionFlags requiredPermission,
            Acl? acl = null)
        {
            PermissionFlags permissions = user.GetEffectivePermissions();

            if (acl != null)
            {
                permissions |= acl.GetPermissions(user);
            }

            return (permissions & requiredPermission) == requiredPermission;
        }
    }
}