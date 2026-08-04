using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class NotificationAlertTemplateEntity : CustomBaseEntity
    {
        public long AlertTemplateId { get; set; }
        public long AlertNotificationId { get; set; }

        public AlertTemplateEntity AlertTemplate { get; set; }
        public AlertNotificationEntity AlertNotification { get; set; }

        /// <summary>
        /// Gets or sets  { False = when & What, True = Resolution  }
        /// </summary>
        public bool IsResolution { get; set; }

        /// <summary>
        // Gets or sets  IsEnable {false = disable True = enable }
        /// </summary>
        public bool IsEnable { get; set; }
    }
}
