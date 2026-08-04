using CF.Domain.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class PreferenceEntity : CustomBaseEntity
    {

        public long UserId { get; set; }

        public long? ConsoleId { get; set; }

        public long? SequenceId { get; set; }

        public long? ViewTypeId { get; set; }

        public virtual ConsoleEntity Console { get; set; }
        public virtual ViewTypeEntity ViewType { get; set; }


    }
}
