using CF.Shared.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DowntimeMessageCategoryModel: DowntimeMessageCategoryUpdateModel
    {
        public List<OrganizationModel> Organizations { get; set; } = new();
    }
}
