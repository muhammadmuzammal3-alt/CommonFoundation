using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ConsoleReturnModel : ConsoleBaseModel
    {
        /// <summary>
        /// Gets or sets the Id.
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// Gets or sets the Colour.
        /// </summary>
        public ColourModel Colour { get; set; }
        
        public ViewTypeModel ViewType { get; set; }

        public List<long> OperationalStatusIds { get; set; }

    }
}
