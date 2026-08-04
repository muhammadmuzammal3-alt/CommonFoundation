using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ReminderUserEntity : CustomBaseEntity
    {
        public long AlertReminderId { get; set; }
        public long UserId { get; set; }

        public AlertReminderEntity AlertReminder { get; set; }
    }
}
