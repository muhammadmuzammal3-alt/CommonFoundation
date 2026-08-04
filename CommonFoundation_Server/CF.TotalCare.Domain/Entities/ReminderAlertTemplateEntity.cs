using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ReminderAlertTemplateEntity : CustomBaseEntity
    {
        public long AlertTemplateId { get; set; }
        public long AlertReminderId { get; set; }

        public AlertTemplateEntity AlertTemplate { get; set; }
        public AlertReminderEntity AlertReminder { get; set; }

        /// <summary>
        // Gets or sets  IsEnable {false = disable True = enable }
        /// </summary>
        public bool IsEnable { get; set; }
    }
}
