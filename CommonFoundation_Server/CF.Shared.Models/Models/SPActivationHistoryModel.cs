using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CF.Shared.Models.Models
{
    public class SPActivationHistoryModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether is active.
        /// </summary>
        public bool CurrentState { get; set; }

        /// <summary>
        /// DateTime at which the record was At current state.
        /// </summary>
        public long Since { get; set; }

        /// <summary>
        /// DateTime at which the record was not current state
        /// </summary>
        public long? Until { get; set; }
    }
}
