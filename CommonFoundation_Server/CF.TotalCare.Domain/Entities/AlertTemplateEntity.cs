using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertTemplateEntity : CustomBaseEntity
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
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool IsDefaultTemplate { get; set; }

        /// <summary>
        /// Gets or sets the OrganizationId.
        /// </summary>
        public long OrganizationId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel Id.
        /// </summary>
        public long CommunicationChannelId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannel.
        /// </summary>
        public virtual CommunicationChannelEntity CommunicationChannel { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelEmail Id.
        /// </summary>
        public long? CommunicationChannelEmailId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelEmail.
        /// </summary>
        public virtual CommunicationChannelEmailEntity CommunicationChannelEmail { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelSMS Id.
        /// </summary>
        public long? CommunicationChannelSMSId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelSMS.
        /// </summary>
        public virtual CommunicationChannelSMSEntity CommunicationChannelSMS { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelVIBER Id.
        /// </summary>
        public long? CommunicationChannelVIBERId { get; set; }

        /// <summary>
        /// Gets or sets the CommunicationChannelVIBER.
        /// </summary>
        public virtual CommunicationChannelVIBEREntity CommunicationChannelVIBER { get; set; }

        public virtual ICollection<NotificationAlertTemplateEntity> NotificationAlertTemplate { get; set; }

        public virtual ICollection<ReminderAlertTemplateEntity> ReminderAlertTemplate { get; set; }

    }
}
