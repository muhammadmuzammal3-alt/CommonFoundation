using CF.Shared.Models;
using System;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The console service point model.
    /// </summary>
    public class ConsoleServicePointModel
    {
        public ServicePointModel ServicePoint { get; set; }

        /// <summary>
        /// Gets or sets the service point id.
        /// </summary>
        public long ServicePointId { get; set; }

        /// <summary>
        /// Gets or sets the operational status id.
        /// </summary>
        public long OperationalStatusId { get; set; }

        /// <summary>
        /// Gets or sets the service point code.
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// Gets or sets the service point description.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the location.
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the longitute.
        /// </summary>
        public decimal? Longitude { get; set; }

        /// <summary>
        /// Gets or sets the latitude.
        /// </summary>
        public decimal? Latitude { get; set; }

        /// <summary>
        /// Gets or sets the last global message created on.
        /// </summary>
        public long? LastGlobalMessageCreatedOn { get; set; } = 1623178800;

        /// <summary>
        /// Gets or sets the last open global message code.
        /// </summary>
        public string LastOpenGlobalMessageCode { get; set; } = "-";

        /// <summary>
        /// Gets or sets the last open global message description.
        /// </summary>
        public string LastOpenGlobalMessageDescription { get; set; } = "-";

        /// <summary>
        /// Gets or sets the last open global message additional data.
        /// </summary>
        public string LastOpenGlobalMessageAdditionalData { get; set; } = "-";

        /// <summary>
        /// Gets or sets the no of pending messages.
        /// </summary>
        public long NoOfPendingMessages { get; set; }

        /// <summary>
        /// Gets or sets the machine image url.
        /// </summary>
        public string MachineImageUrl { get; set; }
    }
}