using System;

namespace CF.TotalCare.Api.Models
{
    public class StartEndTimeSpanModel
    {
        /// <summary>
        /// Gets or sets the from date.
        /// </summary>
        public TimeSpan FromDate { get; set; }

        /// <summary>
        /// Gets or sets the to date.
        /// </summary>
        public TimeSpan ToDate { get; set; }

        /// <summary>
        /// Gets or sets the day in week.
        /// 0 = Sun, 1 = Mon, 2 = Tue, 3 = Wed, 4 = Thu, 5 = Fri, 6 = Sat
        /// </summary>
        public int DayInWeek { get; set; }
    }
}
