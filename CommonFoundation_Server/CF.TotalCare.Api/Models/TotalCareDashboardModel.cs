using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    /// <summary>
    /// The total care dashboard model.
    /// </summary>
    public class TotalCareDashboardModel
    {
        /// <summary>
        /// Gets or sets the console id.
        /// </summary>
        public long ConsoleId { get; set; }

        /// <summary>
        /// Gets or sets the view type id.
        /// </summary>
        public long ViewTypeId { get; set; }

        /// <summary>
        /// Gets or sets the console name.
        /// </summary>
        public string ConsoleName { get; set; }

        /// <summary>
        /// Gets or sets the ColourB.
        /// </summary>
        public string ColourB { get; set; }

        /// <summary>
        /// Gets or sets the console description.
        /// </summary>
        public string ConsoleDescription { get; set; }

        /// <summary>
        /// Gets or sets the console service points.
        /// </summary>
        public List<ConsoleServicePointModel> ConsoleServicePoints { get; set; }
    }
}
