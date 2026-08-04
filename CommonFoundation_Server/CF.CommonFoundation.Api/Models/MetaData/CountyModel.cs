using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The County Model.
    /// </summary>
    public class CountyModel : IdNameModelBase
    {
        /// <summary>
        /// Gets or sets the latin name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NameLatin { get; set; }

        /// <summary>
        /// Gets or sets the geographical dept id.
        /// </summary>
        public int GeographicalDeptId { get; set; }
    }
}
