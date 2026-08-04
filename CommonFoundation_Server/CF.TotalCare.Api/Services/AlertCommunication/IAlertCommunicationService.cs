using System;

namespace CF.TotalCare.Api.Services.AlertCommunication
{
    public interface IAlertCommunicationService
    {
        bool IsAlertStillTriggered(long servicePointId, long globalMessageId);

        void GetAllAlertsThatTriggers(long servicePointId, short servicePointNewStatus, long globalMessageId,
                                            DateTime timeOccured);
    }
}
