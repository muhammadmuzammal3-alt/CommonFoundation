
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The model comprising of id, code and name only.
    /// </summary>
    public class IdCodeNameModelBase : IdNameModelBase
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Code { get; set; }
    }
}
