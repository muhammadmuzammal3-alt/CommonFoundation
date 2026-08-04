namespace CF.TotalCare.Api.Models
{
    public class AlertTemplateRelationalBaseModel
    {
        public long AlertTemplateId { get; set; }

        /// <summary>
        // Gets or sets  IsEnable {false = disable True = enable }
        /// </summary>
        public bool IsEnable { get; set; }


        public AlertTemplateModel AlertTemplate { get; set; }
    }
}
