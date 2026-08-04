using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when adding new Message Catalogue Configuration Mapping.
    /// </summary>
    public class MessageCatalogueConfigurationMappingAddModel
    {
        /// <summary>
        /// Gets or sets the OriginalCode.
        /// </summary>
        public string OriginalCode { get; set; }

        /// <summary>
        /// Gets or sets the Description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the MessageCatalogue Id.
        /// </summary>
        public long MessageCatalogueId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessageId.
        /// </summary>
        public long AllowDuplicateMsgId { get; set; }

        /// <summary>
        /// Gets or sets the ClosingMessagesList.
        /// </summary>
        public List<long> ClosingMessagesList { get; set; }
    }
}
