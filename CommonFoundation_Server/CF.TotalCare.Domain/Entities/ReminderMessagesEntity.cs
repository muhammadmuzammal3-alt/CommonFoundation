using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class ReminderMessagesEntity : CustomBaseEntity
    {
        public long AlertMessagesId { get; set; }
        public long ReminderQueueId { get; set; }

        public ReminderQueueEntity ReminderQueue { get; set; }
        public AlertMessagesEntity AlertMessages { get; set; }
    }
}
