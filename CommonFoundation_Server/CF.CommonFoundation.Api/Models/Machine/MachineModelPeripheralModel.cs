using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The machine model peripheral Model.
    /// </summary>
    public class MachineModelPeripheralModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the machine model id.
        /// </summary>
        [Required]
        public int MachineModelId { get; set; }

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
