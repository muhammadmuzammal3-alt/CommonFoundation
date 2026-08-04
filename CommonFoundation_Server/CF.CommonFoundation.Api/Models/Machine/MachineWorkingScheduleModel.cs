using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The machine holiday profile Model.
    /// </summary>
    public class MachineWorkingScheduleModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        [Required]
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the working schedule id.
        /// </summary>
        [Required]
        public int WorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the working schedule.
        /// </summary>
        public WorkingScheduleModel WorkingSchedule { get; set; }
    }
}
