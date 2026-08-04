using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when updating existing Message Catalogue Configuration Mapping.
    /// </summary>

    public class MessageCatalogueConfigurationMappingUpdateModel : MessageCatalogueConfigurationMappingAddModel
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
