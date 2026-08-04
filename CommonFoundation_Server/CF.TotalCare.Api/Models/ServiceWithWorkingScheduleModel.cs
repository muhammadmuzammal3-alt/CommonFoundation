using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServiceWithWorkingScheduleModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public long Id { get; set; }

        [StringLength(200)]
        public string ServiceName { get; set; }

        public int? WorkingScheduleId { get; set; }

        public short IsCritical { get; set; }

        public WorkingScheduleModel WorkingSchedule { get; set; }
    }
}
