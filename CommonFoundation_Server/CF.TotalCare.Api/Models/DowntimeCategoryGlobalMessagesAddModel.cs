using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class DowntimeCategoryGlobalMessagesAddModel
    {
        public long DowntimeCategorySetupId { get; set; }
        public List<long> GlobalMessageId { get; set; }

    }
}
