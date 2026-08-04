using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class AlertHistoryacknowledgementModel
    {
        /// <summary>
        /// AlertHistory Id
        /// </summary>
        public long AlertHistoryId { get; set; }

        /// <summary>
        /// Gets or sets {1 = Success,2 = In Process & 3 = Failed}
        /// </summary>
        public long Status { get; set; }
    }
}
