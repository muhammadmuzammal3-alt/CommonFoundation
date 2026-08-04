using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Out Of Order Rules Header Entity class is use to migrate its property to database
    /// </summary>
    public partial class OutOfOrderRulesHeaderEntity : CustomBaseEntity
    {
        public OutOfOrderRulesHeaderEntity()
        {
            TblTcoutOfOrderRulesDetails = new HashSet<OutOfOrderRulesDetailEntity>();
        }

        /// <summary>
        /// Gets or sets the RulesGroup Id.
        /// </summary>
        public long RulesGroupId { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the RulesGroup.
        /// </summary>
        public virtual OutOfOrderRulesGroupEntity RulesGroup { get; set; }

        /// <summary>
        /// Gets or sets the TblTcoutOfOrderRulesDetails.
        /// </summary>
        public virtual ICollection<OutOfOrderRulesDetailEntity> TblTcoutOfOrderRulesDetails { get; set; }
    }
}
