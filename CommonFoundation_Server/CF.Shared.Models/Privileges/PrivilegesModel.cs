using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Privileges
{
    public class PrivilegesModel
    {
        /// <summary>
        /// Gets or sets the Screen Id.
        /// </summary>
        [Required]
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the Screen Priviliges.
        /// 0 = None, 1 = Admin, 2 = Custom
        /// </summary>
        [Required]
        public int ScreenPriviliges { get; set; }
    }
}
