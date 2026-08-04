namespace CF.Shared.Models.Privileges
{
    public class AdminReportsModel
    {
        /// <summary>
        /// Gets or sets Report Name
        /// </summary>
        public string ReportName { get; set; }

        /// <summary>
        /// Gets or sets Report Menu Name
        /// </summary>
        public string ReportMenuName { get; set; }

        /// <summary>
        /// Gets or sets the Report Accessor
        /// </summary>
        public int ReportAccessor { get; set; }

        /// <summary>
        /// Gets or sets the Application Id
        /// </summary>
        public int ApplicationId { get; set; }

    }
}
