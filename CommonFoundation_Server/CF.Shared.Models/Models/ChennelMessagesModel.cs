using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class ChennelMessagesModel
    {
        public long AlertHistoryId { get; set; }

        public string MessageBody { get; set; }

        public bool IsEmail { get; set; }

        public bool IsSMS { get; set; }

        public bool IsViber { get; set; }

        public List<string>? Emails { get; set; }

        public List<string>? Numbers { get; set; }

        public EmailAlertUpdateModel EmailSmtp { get; set; }

        public SMSAlertUpdateModel SmsSmtp { get; set; }

        public ViberAlertUpdateModel ViberSmtp { get; set; }
    }
}
