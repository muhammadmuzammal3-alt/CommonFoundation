using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// This class is use as a data transfer object 
    /// when adding Console.
    /// </summary>
    public class ConsoleAddModel: ConsoleBaseModel
    {
        /// <summary>
        /// Gets or sets the OperationalStatus Ids.
        /// </summary>
        public List<long> OperationalStatusIds { get; set; }

        /// <summary>
        /// Gets or sets the ServicePointGroup Ids.
        /// </summary>
        public List<int> ServicePointGroupIds { get; set; }

        /// <summary>
        /// Gets or sets the ServicePoint Ids.
        /// </summary>
        public List<int> ServicePointIds { get; set; }

        /// <summary>
        /// Gets or sets the LocationIds.
        /// </summary>
        public List<int> LocationIds { get; set; }

        /// <summary>
        /// Gets or sets the GlobalCategory Ids.
        /// </summary>
        public List<long> GlobalCategoryIds { get; set; }

        /// <summary>
        /// Gets or sets the GlobalMessage Ids.
        /// </summary>
        public List<long> GlobalMessageIds { get; set; }
    }
}
