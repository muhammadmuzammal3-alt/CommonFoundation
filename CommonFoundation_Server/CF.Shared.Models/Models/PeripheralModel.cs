
using CF.Shared.Models.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The peripheral model.
    /// </summary>
    public class PeripheralModel : IdCodeIntNameModelBase
    {
        /// <summary>
        /// Gets or sets the peripheral type id.
        /// </summary>
        [Required]
        public int? PeripheralTypeId { get; set; }

        /// <summary>
        /// Gets or sets the peripheral type.
        /// </summary>
        public PeripheralsTypeModel PeripheralType { get; set; }
    }
}
