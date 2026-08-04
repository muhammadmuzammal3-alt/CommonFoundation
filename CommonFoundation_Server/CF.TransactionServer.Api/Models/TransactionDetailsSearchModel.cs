using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// The detailed transaction search model.
    /// </summary>
    public class TransactionDetailsSearchModel:DateTimeFilterModel
    {
        private static readonly string SelectAllKey = "-1";

        private List<string> _branches;
        private List<string> _products;

        /// <summary>
        /// Gets a value indicating whether all branches.
        /// </summary>
        public bool AllBranches => _branches != null && _branches.Contains(SelectAllKey);

        /// <summary>
        /// Gets a value indicating whether all products.
        /// </summary>
        public bool AllProducts => _products != null && _products.Contains(SelectAllKey);

        /// <summary>
        /// Gets or sets the branches.
        /// </summary>
        [Required]
        public List<string> Branches { get => _branches; set => _branches = value; }

        /// <summary>
        /// Gets or sets the account types.
        /// </summary>
        [Required]
        public List<string> Products { get => _products; set => _products = value; }
    }
}
