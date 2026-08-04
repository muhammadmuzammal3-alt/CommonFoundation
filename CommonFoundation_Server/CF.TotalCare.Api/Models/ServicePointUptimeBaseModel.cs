namespace CF.TotalCare.Api.Models
{
    public class ServicePointUptimeBaseModel
    {
        public string ExpectedOperationTime { get; set; }

        public string ActualOperationTime { get; set; }

        public double Uptime { get; set; }
    }
}
