using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This colour entity class is use to migrate its property to database
    /// </summary>
    public partial class ColourEntity : CustomBaseEntity
    {
        public ColourEntity()
        {
            TblTcglobalMessages = new HashSet<GlobalMessageEntity>();
        }

        /// <summary>
        /// Gets or sets the ColourB.
        /// </summary>
        public string ColourB { get; set; }

        /// <summary>
        /// Gets or sets the ColourF.
        /// </summary>
        public string ColourF { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the TblTcglobalMessages.
        /// </summary>
        public virtual ICollection<GlobalMessageEntity> TblTcglobalMessages { get; set; }

        public virtual ICollection<ConsoleEntity> TblTconsoles { get; set; }
    }
}
