using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The bulk insert machine working schedule Model.
    /// </summary>
    public class BulkInsertMachineWorkingScheduleModel
    {
        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        [Required]
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the working schedule ids.
        /// </summary>
        [Required]
        public int[] WorkingScheduleIds { get; set; }
    }
}
