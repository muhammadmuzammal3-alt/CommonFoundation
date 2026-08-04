namespace CF.ReportsManager.Api.Models
{
    /// <summary>
    /// Report types model
    /// </summary>
    public class ReportTypesModel
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the Report Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the XmlContent.
        /// </summary>
        public bool? IsActive { get; set; }
    }
}
