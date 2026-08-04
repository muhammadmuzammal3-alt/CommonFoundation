using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The peripherals type entity.
    /// </summary>
    public class PeripheralsTypeEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        [StringLength(50)]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the peripherals which has the peripheral type.
        /// </summary>
        public ICollection<PeripheralEntity> Peripherals { get; set; }
    }
}
