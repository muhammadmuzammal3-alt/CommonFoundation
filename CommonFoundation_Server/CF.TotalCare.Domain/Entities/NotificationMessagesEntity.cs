using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class NotificationMessagesEntity : CustomBaseEntity
    {
        public long AlertMessagesId { get; set; }
        public long NotificationQueueId { get; set; }

        public NotificationQueueEntity NotificationQueue { get; set; }
        public AlertMessagesEntity AlertMessages { get; set; }
    }
}
