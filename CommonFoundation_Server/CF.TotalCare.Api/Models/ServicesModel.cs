using CF.Shared.Models;
using CF.Shared.Models.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServicesModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        [StringLength(200)]
        public string ServiceName { get; set; }

        public string? Description { get; set; }

        public short IsCritical { get; set; }
        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        public bool? IsActive { get; set; }

        public int? WorkingScheduleId { get; set; }

        public WorkingScheduleReadModel WorkingSchedule { get; set; }
    }

}
