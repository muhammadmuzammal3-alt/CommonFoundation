using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// The date time search model.
    /// FROM DATE: default today (date format DD/MM/YYYY)
    /// UNTIL DATE: default today(date format DD/MM/YYYY)
    /// </summary>
    public class DateTimeFilterModel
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

        /// <summary>
        /// Overriding the ToString to generate string representation of the object
        /// Mainly to be used to logging.
        /// </summary>
        /// <returns>JSON string of the current object.</returns>
        public override string ToString()
        {
            return JsonSerializer.Serialize(this);
        }
    }
}
