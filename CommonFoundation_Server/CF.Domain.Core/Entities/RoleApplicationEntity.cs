using CF.Domain.Core.Entities.AppContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class RoleApplicationEntity: BaseEntity
    {
        public int ApplicationId { get; set; }

        public ApplicationEntity Application { get; set; }

        /// <summary>
        /// Gets or sets the role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the role.
        /// </summary>
        public RoleEntity Role { get; set; }
    }
}
