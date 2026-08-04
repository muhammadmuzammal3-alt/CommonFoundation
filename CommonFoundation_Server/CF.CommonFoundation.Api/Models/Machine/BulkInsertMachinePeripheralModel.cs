using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The bulk insert machine peripheral Model.
    /// </summary>
    public class BulkInsertMachinePeripheralModel
    {
        /// <summary>
        /// Gets or sets the machine id.
        /// </summary>
        [Required]
        public int MachineId { get; set; }

        /// <summary>
        /// Gets or sets the peripheral ids.
        /// </summary>
        [Required]
        public int[] PeripheralIds { get; set; }
    }
}
