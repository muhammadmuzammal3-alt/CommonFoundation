using System.Collections.Generic;

namespace CF.ReportsManager.Api.Models
{
    /// <summary>
    /// The reports Model
    /// </summary>
    public class AdminReportsModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Report Name.
        /// </summary>
        public string ReportName { get; set; }

        /// <summary>
        /// Gets or sets the XmlContent.
        /// </summary>
        public bool? IsActive { get; set; }

        /// <summary>
        /// Gets or sets a datasource name  
        /// </summary>
        public string DataSourceName { get; set; }

        /// <summary>
        /// Gets or sets aReportDescription
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets ReportMenuName 
        /// </summary>
        public string ReportMenuName { get; set; }

        /// <summary>
        /// Gets or sets a IsReportActivated
        /// </summary>
        public bool IsActivated { get; set; }

        /// <summary>
        /// Gets or sets a ReportType  
        /// </summary>
        public int? ReportTypeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public DataSourceModel DataSource { get; set; }

        /// <summary>
        /// Gets or sets report type
        /// </summary>
        public ReportTypesModel ReportType { get; set; }

        /// <summary>
        /// Gets or sets the list of ApplicationsReportModel.
        /// </summary>
        public List<ApplicationModel> Applications { get; set; }

        /// <summary>
        /// Gets or sets the list of RolesReportModel.
        /// </summary>
        public List<RolesModel> Roles { get; set; }
    }
}
