using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace AccessControlLibrary.Permissions
{
    public class PermissionNode
    {
        public string Name { get; }
        public PermissionNode? Parent { get; }
        public List<PermissionNode> Children { get; } = new();

        public PermissionNode(string name, PermissionNode? parent = null)
        {
            Name = name;
            Parent = parent;
            Parent?.Children.Add(this);
        }

        public bool IsChildOf(PermissionNode node)
        {
            var current = Parent;
            while (current != null)
            {
                if (current == node)
                    return true;

                current = current.Parent;
            }
            return false;
        }
    }
}
