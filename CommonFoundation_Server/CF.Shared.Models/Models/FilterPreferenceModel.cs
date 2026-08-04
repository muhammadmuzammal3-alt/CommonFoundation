using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class FilterPreferenceModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the screen id.
        /// </summary>
        public int ScreenId { get; set; }

        /// <summary>
        /// Gets or sets the FilterType.{1 = Active Only, 2 = All, 3 = Deleted}
        /// </summary>
        public int FilterType { get; set; }
    }
}
