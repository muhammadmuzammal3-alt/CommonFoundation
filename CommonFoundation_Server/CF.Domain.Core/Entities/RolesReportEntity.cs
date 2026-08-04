using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class RolesReportEntity: BaseEntity
    {
        public int RoleId { get; set; }
        public int ReportId { get; set; }
        public RoleEntity Role { get; set; }
        public ReportEntity Report { get; set; }
    }
}
