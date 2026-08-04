using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DowntimeMessageModel: DowntimeMessageCategoryUpdateModel
    {
        public DowntimeCategorySetupModel DowntimeCategorySetup { get; set; } 
    }
}
