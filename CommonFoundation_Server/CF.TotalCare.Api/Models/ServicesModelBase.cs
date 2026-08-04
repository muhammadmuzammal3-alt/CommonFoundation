using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TotalCare.Api.Models
{
    public class ServicesModelBase
    {
        public ServicesModel Service { get; set; }

        public string Status { get; set; }

        public List<ServiceRulesMessageCodesModel> Rules { get; set; }
    }
}
