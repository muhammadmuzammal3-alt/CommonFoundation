using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The bulk insert machine model peripheral Model.
    /// </summary>
    public class BulkInsertMachineModelPeripheralModel
    {
        /// <summary>
        /// Gets or sets the machine model id.
        /// </summary>
        [Required]
        public int MachineModelId { get; set; }

        /// <summary>
        /// Gets or sets the peripheral ids.
        /// </summary>
        [Required]
        public int[] PeripheralIds { get; set; }
    }
}
