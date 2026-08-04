using CF.TotalCare.Api.Helpers;
using CF.TotalCare.Api.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CF.TotalCare.Api.Services.InsertNewMassegeInDatabase
{
    public interface IInsertNewMessageInDB
    {

        /// <summary>
        /// Post Method To Insert New Message Into TCMessageReceived Table
        /// </summary>
        /// <param name="model">The KioskIncidentModel To Get Request Body </param>
        public void PostAsync(WSClientInfo clientInfo, KioskIncidentModel model, CancellationToken token);
    }
}
