using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class DowntimeCategorySetupEntity : CustomBaseEntity
    {
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the ParentId .
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// Gets or sets the Sequence Id.
        /// </summary>
        public long SequenceId { get; set; }

        public DowntimeCategorySetupEntity Parent { get; set; }

        public long DowntimeMessageCategoryId { get; set; }
        public DowntimeMessageCategoryEntity DowntimeMessageCategory { get;set;}

        /// <summary>
        /// Gets or sets the GlobalMessages.
        /// </summary>
        public virtual ICollection<GlobalMessageEntity> GlobalMessages { get; set; }
    }
}
