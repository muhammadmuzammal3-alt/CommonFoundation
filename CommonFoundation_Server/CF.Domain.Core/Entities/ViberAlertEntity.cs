using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ViberAlertEntity : BaseEntity
    {
        /// <summary>
        /// Gets or sets the IsSMSAlertActive.
        /// </summary>
        public bool IsViberAlertActive { get; set; }

        /// <summary>
        /// Gets or sets the ProviderName
        /// </summary>
        [StringLength(200)]
        public string ProviderName { get; set; }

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

        /// <summary>
        /// Gets or sets the FallBackToSms.
        /// </summary>
        public bool FallBackToSms { get; set; }

        /// <summary>
        /// Gets or sets the URL.
        /// </summary>
        [StringLength(200)]
        public string SmsUrl { get; set; }

        /// <summary>
        /// Gets or sets the JSONTemplate.
        /// </summary>
        public string SmsJsonTemplate { get; set; }
    }
}
