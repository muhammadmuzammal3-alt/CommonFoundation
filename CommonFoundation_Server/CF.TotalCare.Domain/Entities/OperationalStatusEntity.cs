using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.TotalCare.Domain.Entities
{
    public class OperationalStatusEntity
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public ICollection<ConsoleOperationalStatusMappingEntity> ConsoleOpeartionalMapping { get; set; }

        public virtual ICollection<AlertOperationalStatusEntity> AlertOperationalStatus { get; set; }

    }
}
