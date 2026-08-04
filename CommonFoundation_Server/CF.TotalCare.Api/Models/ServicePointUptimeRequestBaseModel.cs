using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServicePointUptimeRequestBaseModel
    {
        /// <summary>
        /// Gets or sets the from date.
        /// </summary>
        [Required]
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets the to date.
        /// </summary>
        public string? ToDate { get; set; }

    }
}
