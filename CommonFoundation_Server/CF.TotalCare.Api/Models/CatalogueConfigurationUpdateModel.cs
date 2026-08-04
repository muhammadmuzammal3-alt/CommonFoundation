using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when updating existing catalogue configuration.
    /// </summary>
    public class CatalogueConfigurationUpdateModel : CatalogueConfigurationAddModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        [Required]
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
