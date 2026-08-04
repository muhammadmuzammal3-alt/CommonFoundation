using CF.Domain.Core.Entities.AppContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    public class ReportEntity : BaseEntity
    {
        public string ReportName { get; set; }
        public string XmlContent { get; set; }
        public string DataSourceName { get; set; }
        public string Description { get; set; }
        public string ReportMenuName { get; set; }
        public bool IsActivated { get; set; } = true;
        public int ReportTypeId { get; set; }
        public ReportTypeEntity ReportType { get; set; }
        public ICollection<ApplicationReportEntity> ApplicationsReport { get; set; }
        public ICollection<RolesReportEntity> RolesReports { get; set; }
    }
}
