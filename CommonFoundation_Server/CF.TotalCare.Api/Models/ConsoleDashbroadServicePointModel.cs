using CF.Shared.Models;

namespace CF.TotalCare.Api.Models
{
    public class ConsoleDashbroadServicePointModel
    {
        public long SPId { get; set; }
        public string SPCode { get; set; }
        public string SPdescription { get; set; }
        public LocationModel SPLocation { get; set; }
        public string GlobalMessageCode { get; set; }
        public string GlobalMessageDescription { get; set; }
        public string KioskImage { get; set; }
    }
}
