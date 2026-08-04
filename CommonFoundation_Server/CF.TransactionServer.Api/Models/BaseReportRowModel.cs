namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// Base report row model
    /// </summary>
    public class BaseReportRowModel
    {
        /// <summary>
        /// Gets or sets row id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets row type
        /// 0 = Data Row, 1 = Sub Total, 2 = Grand Total
        /// </summary>
        public int RowType { get; set; } = GetDataRowType();

        /// <summary>
        /// Is Active (by default - true)
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Get data row type
        /// </summary>
        /// <returns>0</returns>
        public static int GetDataRowType() => 0;

        /// <summary>
        /// Get sub total row type
        /// </summary>
        /// <returns>1</returns>
        public static int GetSubTotalRowType() => 1;

        /// <summary>
        /// Get grand total row type
        /// </summary>
        /// <returns>2</returns>
        public static int GetGrandTotalRowType() => 2;
    }
}
