using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The machine peripheral Model.
    /// </summary>
    public class MachinePeripheralModel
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
        /// Gets or sets the peripheral id.
        /// </summary>
        [Required]
        public int PeripheralId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the peripheral.
        /// </summary>
        public PeripheralModel Peripheral { get; set; }
    }
}
