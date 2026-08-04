using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ReportTypeEntity : BaseEntity
    {
        public string Name { get; set; }
        public ICollection<ReportEntity> Report { get; set; }
    }
}
