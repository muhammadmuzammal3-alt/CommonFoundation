using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class AlertTemplateAddModel
    {
        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        [StringLength(50)]
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the ShortDescription.
        /// </summary>
        [StringLength(100)]
        public string ShortDescription { get; set; }

        /// <summary>
        /// Gets or sets the LongDescription.
        /// </summary>
        [StringLength(500)]
        public string LongDescription { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationId.
        /// </summary>
        public long OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel Id.
        /// </summary>
        public long CommunicationChannelId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelEmail
        /// </summary>
        public CommunicationChannelEmailModel? CommunicationChannelEmail { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelSMS
        /// </summary>
        public CommunicationChannelSMSModel? CommunicationChannelSMS { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelVIBER
        /// </summary>
        public CommunicationChannelVIBERModel? CommunicationChannelVIBER { get; set; }
    }
}
