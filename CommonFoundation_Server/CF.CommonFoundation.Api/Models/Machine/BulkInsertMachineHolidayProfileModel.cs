using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The bulk insert machine holiday profile Model.
    /// </summary>
    public class BulkInsertMachineHolidayProfileModel
    {
        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        [Required]
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile ids.
        /// </summary>
        [Required]
        public int[] HolidayProfileIds { get; set; }
    }
}
