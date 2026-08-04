using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class SMSAlertEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the IsSMSAlertActive.
        /// </summary>
        public bool IsSmsAlertActive { get; set; }

        /// <summary>
        /// Gets or sets the 1 = UTF-8, 2 = GSM
        /// </summary>
        public int? EncodingId { get; set; }

        /// <summary>
        /// Gets or sets the geographical dept.
        /// </summary>
        public EncodingEntity Encoding { get; set; }

        /// <summary>
        /// Gets or sets the APIKey.
        /// </summary>
        public string ApiKey { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        [StringLength(200)]
        public string Url { get; set; }

        /// <summary>
        /// Gets or sets the JSONTemplate.
        /// </summary>
        public string JsonTemplate { get; set; }
    }
}
