namespace CF.TotalCare.Api.Models
{
    public class ServicesServicePointGroupsModel
    {
        public long ServiceId { get; set; }

        public long ServicePointGroupId { get; set; }

        public short IsCritical { get; set; }
    }
}
