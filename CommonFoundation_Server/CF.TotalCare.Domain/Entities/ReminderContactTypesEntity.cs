using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ReminderContactTypesEntity : CustomBaseEntity
    {
        public long AlertReminderId { get; set; }
        public long ContactTypesId { get; set; }

        public AlertReminderEntity AlertReminder { get; set; }
    }
}
