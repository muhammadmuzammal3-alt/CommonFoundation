using CF.Shared.Models.Models;

namespace CF.TotalCare.Api.Models
{
    public class ServiceAvailabilityModel: ServicePointUptimeBaseModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleReadModel WorkingSchedule { get; set; }
    }
}
