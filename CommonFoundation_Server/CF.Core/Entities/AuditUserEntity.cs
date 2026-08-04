using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Core.Entities
{
    public class AuditUserEntity : BaseEntity
    {

        /// <summary>
        /// Gets or sets the audit user.
        /// </summary>
        [StringLength(200)]
        public string AuditUser { get; set; }
    }
}
