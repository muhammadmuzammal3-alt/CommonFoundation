using System.Collections.Generic;

namespace CF.TransactionServer.Api.Constants
{
    /// <summary>
    /// Order status constants
    /// </summary>
    public static class OrderStatus
    {
        /// <summary>
        /// 0
        /// </summary>
        public static readonly int NotProcessed = 0;

        /// <summary>
        /// 1
        /// </summary>
        public static readonly int InProcess = 1;

        /// <summary>
        /// 2
        /// </summary>
        public static readonly int CanceledByUser = 2;

        /// <summary>
        /// 3
        /// </summary>
        public static readonly int CanceledByTimeout = 3;

        /// <summary>
        /// 4
        /// </summary>
        public static readonly int WaitForDelivery = 4;

        /// <summary>
        /// 5
        /// </summary>
        public static readonly int Completed = 5;

        /// <summary>
        /// 6
        /// </summary>
        public static readonly int Refused = 6;

        /// <summary>
        /// 6
        /// </summary>
        public static readonly int? Unknown = null;

        /// <summary>
        /// Dictionary of Order status
        /// </summary>
        public static readonly Dictionary<string, int?> orderStatuses = new()
        {
            { nameof(NotProcessed), NotProcessed },
            { nameof(InProcess), InProcess },
            { nameof(CanceledByUser), CanceledByUser },
            { nameof(CanceledByTimeout), CanceledByTimeout },
            { nameof(WaitForDelivery), WaitForDelivery },
            { nameof(Completed), Completed },
            { nameof(Refused), Refused }
            //{ nameof(Unknown), Unknown }

        };
    }
}
