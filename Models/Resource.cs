using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessControlLibrary.Models
{
    public class Resource
    {
        public string Id { get; }

        public Resource(string id)
        {
            Id = id;
        }
    }
}
