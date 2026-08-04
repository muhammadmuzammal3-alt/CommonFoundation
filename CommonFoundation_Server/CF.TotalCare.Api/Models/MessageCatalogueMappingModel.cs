namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when retriving Message Catalogue Configuration Mapping.
    /// </summary>
    public class MessageCatalogueMappingModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the OriginalCode.
        /// </summary>
        public string OriginalCode { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the IsActive.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets the MessageCatalogue Id.
        /// </summary>
        public long MessageCatalogueId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the AllowDuplicateMsg.
        /// </summary>
        public SeverityModel AllowDuplicateMsg { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessagesModel GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the MessageCatalogue.
        /// </summary>
        public virtual CatalogueConfigurationModel MessageCatalogue { get; set; }
    }
}
