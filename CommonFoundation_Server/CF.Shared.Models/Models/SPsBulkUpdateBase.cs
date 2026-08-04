using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class SPsBulkUpdateBase
    {
        /// <summary>
        /// Gets or sets the working schedule id.
        /// </summary>
        public int? WorkingScheduleId { get; set; }

        /// <summary>
        /// Gets or sets the holiday profile id.
        /// </summary>
        public int? HolidayProfileId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool? IsActivated { get; set; }

    }
}
