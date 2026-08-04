using CF.TotalCare.Api.Models;

namespace TMA.Simulated.Models
{
    /// <summary>
    /// The heartbeat response model.
    /// </summary>
    public class HeartbeatResponseModel : HeartbeatRequestModel
    {
        /// <summary>
        /// Gets or sets the client id.
        /// </summary>
        public string ClientId { get; set; }
    }
}
