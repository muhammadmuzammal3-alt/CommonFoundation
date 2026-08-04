using System.Collections.Generic;

namespace CF.Shared.Models.Models.Base
{
    /// <summary>
    /// The filter data model base.
    /// </summary>
    public class FilterDataModelBase
    {
        /// <summary>
        /// Gets or sets the ids.
        /// </summary>
        public List<long> Ids { get; set; }
    }

    /// <summary>
    /// The sequence model.
    /// </summary>
    public class SequenceModel : FilterDataModelBase { }
}
