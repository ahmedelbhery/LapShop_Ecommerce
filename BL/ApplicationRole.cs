using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    internal class ApplicationRole : IdentityRole
    {
        public string? RolePermisstion { get; set; }
    }
}
