using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Out Of Order Summary Entity class is use to migrate its property to database
    /// </summary>
    public partial class OutOfOrderSummaryEntity : CustomBaseEntity
    {
        public OutOfOrderSummaryEntity()
        {
            TblTcoutOfOrderDetails = new HashSet<OutOfOrderDetailEntity>();
        }

        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the OperationDate.
        /// </summary>
        public DateTime OperationDate { get; set; }

        /// <summary>
        /// Gets or sets the ExpectedOperationTime.
        /// </summary>
        public int? ExpectedOperationTime { get; set; }

        /// <summary>
        /// Gets or sets the ActualOperationTime.
        /// </summary>
        public int? ActualOperationTime { get; set; }

        /// <summary>
        /// Gets or sets the TblTcoutOfOrderDetails.
        /// </summary>
        public virtual ICollection<OutOfOrderDetailEntity> TblTcoutOfOrderDetails { get; set; }
    }
}
