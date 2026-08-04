using CF.Domain.Core.Entities.AppContainer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Domain.Core.Entities
{
    /// <summary>
    /// The ApplicationsReport Entity
    /// </summary>
    public class ApplicationReportEntity: BaseEntity
    {
        public int ReportId { get; set; }
        public int ApplicationId { get; set; }
        public ReportEntity Report { get; set; }
        public ApplicationEntity Application { get; set; }
    }
}
