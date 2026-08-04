using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;

#nullable disable

namespace CF.TotalCare.Domain.Entities
{
    /// <summary>
    /// This Incomming Message Entity class is use to migrate its property to database
    /// </summary>
    public partial class IncommingMessageEntity : CustomBaseEntity
    {
        public IncommingMessageEntity()
        {
            InverseCloseByMessage = new HashSet<IncommingMessageEntity>();
            TblTcmessageComments = new HashSet<MessageCommentEntity>();
            TblTcmessageCustoms = new HashSet<MessageCustomEntity>();
        }

        /// <summary>
        /// Gets or sets the ServicePoint Id.
        /// </summary>
        public long ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the MessageCatalogeMapping Id.
        /// </summary>
        public long MessageCatalogeMappingId { get; set; }

        /// <summary>
        /// Gets or sets the TimeOccured.
        /// </summary>
        public DateTime TimeOccured { get; set; }

        /// <summary>
        /// Gets or sets the TimeReceived.
        /// </summary>
        public DateTime TimeReceived { get; set; }

        /// <summary>
        /// Gets or sets the LastReceivedUpdate.
        /// </summary>
        public DateTime LastReceivedUpdate { get; set; }

        /// <summary>
        /// Gets or sets the TimeClosed.
        /// </summary>
        public DateTime? TimeClosed { get; set; }

        /// <summary>
        /// Gets or sets the event started.
        /// </summary>
        public long EventStarted { get; set; }

        /// <summary>
        /// Gets or sets the event stopped.
        /// </summary>
        public long? EventStopped { get; set; }

        /// <summary>
        /// Gets or sets the Additional Data.
        /// </summary>
        public string AdditionalData { get; set; }

        /// <summary>
        /// Gets or sets the MessageStatus.
        /// False: message closed. True: message open.
        /// </summary>
        public bool MessageStatus { get; set; }

        /// <summary>
        /// Gets or sets the Severity Id.
        /// </summary>
        public long SeverityId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Id.
        /// </summary>
        public long GlobalMessageId { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage.
        /// </summary>
        public virtual GlobalMessageEntity GlobalMessage { get; set; }

        /// <summary>
        /// Gets or sets the Global Message Code.
        /// </summary>
        public string GlobalMessageCode { get; set; }

        /// <summary>
        /// Gets or sets the Colour Id.
        /// </summary>
        public long ColourId { get; set; }

        /// <summary>
        /// Gets or sets the MessageReceived Id.
        /// </summary>
        public long MessageReceivedId { get; set; }

        /// <summary>
        /// Gets or sets the CloseByMessageId.
        /// </summary>
        public long? CloseByMessageId { get; set; }

        /// <summary>
        /// Gets or sets the Severity.
        /// </summary>
        public virtual SeverityEntity Severity { get; set; }

        /// <summary>
        /// Gets or sets the CloseByMessage.
        /// </summary>
        public virtual IncommingMessageEntity CloseByMessage { get; set; }

        /// <summary>
        /// Gets or sets the MessageReceived.
        /// </summary>
        public virtual MessagesReceivedEntity MessageReceived { get; set; }

        /// <summary>
        /// Gets or sets the InverseCloseByMessage.
        /// </summary>
        public virtual ICollection<IncommingMessageEntity> InverseCloseByMessage { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageComments.
        /// </summary>
        public virtual ICollection<MessageCommentEntity> TblTcmessageComments { get; set; }

        /// <summary>
        /// Gets or sets the TblTcmessageCustoms.
        /// </summary>
        public virtual ICollection<MessageCustomEntity> TblTcmessageCustoms { get; set; }
    }
}
