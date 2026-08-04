
using System.Collections.Generic;

namespace CF.Shared.Models
{
    /// <summary>
    /// The service point group Model.
    /// </summary>
    public class ServicePointGroupModel : IdCodeNameModelBase
    {
        /// <summary>
        /// Gets or sets the service point ids.
        /// </summary>
        public int[] ServicePointIds { get; set; }

        /// <summary>
        /// Gets or sets the user group ids.
        /// </summary>
        public int[] UserGroupIds { get; set; }

        /// <summary>
        /// ContactIds
        /// </summary>
        public List<int> ContactIds { get; set; }
    }
}
