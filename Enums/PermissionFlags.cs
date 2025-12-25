using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace AccessControlLibrary.Enums
{
    [Flags]
    public enum PermissionFlags
    {
        None = 0,
        Read = 1 << 0,
        Write = 1 << 1,
        Delete = 1 << 2,
        Execute = 1 << 3,
        Full = Read | Write | Delete | Execute
    }
}