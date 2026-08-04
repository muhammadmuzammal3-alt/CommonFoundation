using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The service point entity.
    /// </summary>
    public class ServicePointEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the ServicePoint code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint's LocationId.
        /// </summary>
        [Required]
        public int LocationId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint's WorkingScheduleId.
        /// </summary>
        [Required]
        public int WorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint's HolidayProfileId.
        /// </summary>
        [Required]
        public int HolidayProfileId { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint's MachineId.
        /// </summary>
        [Required]
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the inactivation date.
        /// </summary>
        public long? InactivationDate { get; set; }

        /// <summary>
        /// Gets or sets the inactivation reason id.
        /// </summary>
        public int? InactivationReasonId { get; set; }

        /// <summary>
        /// Gets or sets the ip address.
        /// </summary>
        public string IPAddress { get; set; }

        /// <summary>
        /// Gets or sets the computer name.
        /// </summary>
        public string ComputerName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether ip address is selected or not.
        /// </summary>
        public bool IsIPAddressSelected { get; set; }

        /// <summary>
        /// Gets or sets a value IsActivated.
        /// </summary>
        public bool IsActivated { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint's location.
        /// </summary>
        public LocationEntity Location { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleEntity WorkingSchedule { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile.
        /// </summary>
        public HolidayProfileEntity HolidayProfile { get; set; }

        /// <summary>
        /// Gets or sets the machine.
        /// </summary>
        public MachineEntity Machine { get; set; }

        /// <summary>
        /// Gets or sets the inactivation reason.
        /// </summary>
        public InactivationReasonEntity InactivationReason { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroups associated with the ServicePoint.
        /// </summary>
        public ICollection<ServicePointGroupSPEntity> ServicePointGroupSPs { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroups associated with the ServicePoint.
        /// </summary>
        public ICollection<ContactServicePointEntity> ContactServicePoints { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroups associated with the ServicePoint.
        /// </summary>
        public ICollection<ServicePointActivationHistoryEntity> ServicePointActivationHistories { get; set; }
    }
}
