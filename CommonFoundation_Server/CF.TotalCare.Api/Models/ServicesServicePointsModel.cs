namespace CF.TotalCare.Api.Models
{
    public class ServicesServicePointsModel
    {
        public long ServiceId { get; set; }

        public long ServicePointId { get; set; }

        public short IsCritical { get; set; }
    }
}
