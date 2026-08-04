using CF.Shared.Models;
using System.ComponentModel.DataAnnotations;

namespace CF.CommonFoundation.Api.Models
{
    /// <summary>
    /// The Geographical Departments Model.
    /// </summary>
    public class DeptsModel : IdNameModelBase
    {
        /// <summary>
        /// Gets or sets the latin name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string NameLatin { get; set; }

        /// <summary>
        /// Gets or sets the country id.
        /// </summary>
        public int CountryId { get; set; }
    }
}
