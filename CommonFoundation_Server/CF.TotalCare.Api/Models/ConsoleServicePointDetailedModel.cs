using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The console service point detailed model.
    /// </summary>
    public class ConsoleServicePointDetailedModel
    {
        /// <summary>
        /// Gets or sets the service point id.
        /// </summary>
        public int ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the operational status id.
        /// </summary>
        public int OperationalStatusId { get; set; }

        /// <summary>
        /// Gets or sets the code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the pending messages.
        /// </summary>
        public List<InCommingMessagesModel> PendingMessages { get; set; }

        /// <summary>
        /// Gets or sets the all messages.
        /// </summary>
        public List<InCommingMessagesModel> AllMessages { get; set; }
    }
}
