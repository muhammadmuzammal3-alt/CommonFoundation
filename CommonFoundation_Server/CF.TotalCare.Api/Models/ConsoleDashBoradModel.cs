using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class ConsoleDashBoradModel
    {
        public long Id { get; set; }
        public ViewTypeModel ViewType { get; set; }=new ViewTypeModel();
        public List<ConsoleDashbroadServicePointModel> AllServicePoints { get; set; } = new List<ConsoleDashbroadServicePointModel>();
    }
}
