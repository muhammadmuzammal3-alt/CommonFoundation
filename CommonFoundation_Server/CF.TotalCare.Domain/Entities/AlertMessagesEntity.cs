using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class AlertMessagesEntity : CustomBaseEntity
    {
        public string MessageBody { get; set; }

        public bool IsEmail { get; set; }

        public bool IsSMS { get; set; }

        public bool IsViber { get; set; }

        public bool IsResolution { get; set; }
    }
}
