using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when adding new catalogue configuration.
    /// </summary>
    public class CatalogueConfigurationAddModel
    {
        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [Required]
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        [Required]
        public string Description { get; set; }
    }
}
