namespace CF.TotalCare.Api.Models
{
    public class AlertTemplateRelationalModel: AlertTemplateRelationalBaseModel
    {
        /// <summary>
        /// Gets or sets  { False = when & What, True = Resolution  }
        /// </summary>
        public bool IsResolution { get; set; }

    }
}
