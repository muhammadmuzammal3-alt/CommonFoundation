using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Out Of Order Rules Group Entity class is use to migrate its property to database
    /// </summary>
    public partial class OutOfOrderRulesGroupEntity : CustomBaseEntity
    {
        public OutOfOrderRulesGroupEntity()
        {
            TblTcoutOfOrderRulesHeaders = new HashSet<OutOfOrderRulesHeaderEntity>();
        }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the IsDefault.
        /// </summary>
        public bool? IsDefault { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup Id.
        /// </summary>
        public long? ServicePointGroupId { get; set; }

        /// <summary>
        /// Gets or sets the TblTcoutOfOrderRulesHeaders.
        /// </summary>
        public virtual ICollection<OutOfOrderRulesHeaderEntity> TblTcoutOfOrderRulesHeaders { get; set; }
    }
}
