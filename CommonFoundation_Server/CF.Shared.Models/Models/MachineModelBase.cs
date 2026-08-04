using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The machine Model base.
    /// </summary>
    public class MachineModelBase
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the serial number.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public virtual string SerialNumber { get; set; }

        /// <summary>
        /// Gets or sets the production date.
        /// Utc format.
        /// </summary>
        public long? ProductionDate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
