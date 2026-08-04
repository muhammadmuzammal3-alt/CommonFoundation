using CF.Domain.Core.Entities;
using CF.Shared.Models.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.Shared.Models
{
    /// <summary>
    /// The organization Model.
    /// </summary>
    public class OrganizationModel
    {
        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the organization type id.
        /// </summary>
        [Required]
        public int OrganizationTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = "";

        /// <summary>
        /// Gets or sets the address id.
        /// </summary>
        public int? AddressId { get; set; }

        /// <summary>
        /// Gets or sets the DateFormat id.
        /// </summary>
        public int DateFormatId { get; set; }

        /// <summary>
        /// Gets or sets the ThousandSeparator id.
        /// </summary>
        public int ThousandSeparatorId { get; set; }

        /// <summary>
        /// Gets or sets the DecimalSeparatorId id.
        /// </summary>
        public int DecimalSeparatorId { get; set; }

        /// <summary>
        /// Gets or sets the phone.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        [MaxLength(50)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader1.
        /// </summary>
        [MaxLength(50)]
        public string ReportHeader1 { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader2.
        /// </summary>
        [MaxLength(50)]
        public string ReportHeader2 { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader3.
        /// </summary>
        [MaxLength(50)]
        public string ReportHeader3 { get; set; }

        /// <summary>
        /// Gets or sets the ReportHeader3.
        /// </summary>
        [MaxLength(256)]
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets the AllowedDomains.
        /// </summary>
        public string AllowedDomains { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether active or not.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// ContactIds
        /// </summary>
        public List<int> ContactIds { get; set; }

        /// <summary>
        /// Gets or sets DateFormatEntity.
        /// </summary>
        public DateFormatModel DateFormat { get; set; }

        /// <summary>
        /// Gets or sets ThousandSeparator.
        /// </summary>
        public ThousandSeparatorModel ThousandSeparator { get; set; }

        /// <summary>
        /// Gets or sets DecimalSeparator.
        /// </summary>
        public ThousandSeparatorModel DecimalSeparator { get; set; }

        /// <summary>
        /// Gets or sets the organization type model.
        /// </summary>
        public OrganizationTypeModel OrganizationType { get; set; }

        /// <summary>
        /// Gets or sets the EmailAlert id.
        /// </summary>
        public int? EmailAlertId { get; set; }

        /// <summary>
        /// Gets or sets CommunicationChannelEmail.
        /// </summary>
        public EmailAlertUpdateModel CommunicationChannelEmail { get; set; }

        /// <summary>
        /// Gets or sets the SMSAlert id.
        /// </summary>
        public int? SMSAlertId { get; set; }

        /// <summary>
        /// Gets or sets CommunicationChannelSms.
        /// </summary>
        public SMSAlertUpdateModel CommunicationChannelSms { get; set; }

        /// <summary>
        /// Gets or sets the ViberAlert id.
        /// </summary>
        public int? ViberAlertId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelViber model.
        /// </summary>
        public ViberAlertUpdateModel CommunicationChannelViber { get; set; }

        /// <summary>
        /// Gets or sets the organization location.
        /// </summary>
        public LocationModel Location { get; set; }

        /// <summary>
        /// Gets or sets the organization locations.
        /// </summary>
        public List<LocationModel> Locations { get; set; } = new();
    }
}
