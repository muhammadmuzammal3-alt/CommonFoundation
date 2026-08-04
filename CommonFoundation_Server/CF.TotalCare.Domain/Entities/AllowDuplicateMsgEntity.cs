using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AllowDuplicateMsgEntity
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [StringLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageCatalogueMappings.
        /// </summary>
        public virtual ICollection<MessageCatalogueMappingEntity> TblTcmessageCatalogueMappings { get; set; }
    }
}
