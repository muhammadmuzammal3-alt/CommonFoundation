
using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The peripheral entity.
    /// </summary>
    public class PeripheralEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        [StringLength(50)]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the peripheral type id.
        /// </summary>
        public int PeripheralTypeId { get; set; }

        /// <summary>
        /// Gets or sets the peripheral type of the peripheral.
        /// </summary>
        public PeripheralsTypeEntity PeripheralType { get; set; }
    }
}
