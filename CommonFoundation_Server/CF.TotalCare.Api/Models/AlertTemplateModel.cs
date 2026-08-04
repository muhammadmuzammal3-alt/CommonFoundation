using CF.Shared.Models;
using System.Collections.Generic;

namespace CF.TotalCare.Api.Models
{
    public class AlertTemplateModel: AlertTemplateUpdateModel
    {
        public IdNameModelBase Organization { get; set; }

        public CommunicationChannelModel CommunicationChannel { get; set; }

    }
}
