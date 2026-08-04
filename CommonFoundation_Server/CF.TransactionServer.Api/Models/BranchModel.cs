namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// The branch model.
    /// </summary>
    public class BranchModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BranchModel"/> class.
        /// </summary>
        /// <param name="name">The name.</param>
        public BranchModel(string name)
        {
            var strs = name.Split('-');

            Id = $"{strs[0]}-{strs[1]}";
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BranchModel"/> class.
        /// </summary>
        /// <param name="branch">The branch.</param>
        /// <param name="apsNo">The aps no.</param>
        /// <param name="nameDesc">The name desc.</param>
        public BranchModel(string branch, string apsNo, string nameDesc)
            : this($"{branch}-{apsNo}-{nameDesc}") { }

        /// <summary>
        /// Gets or sets the id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Gets or sets the name.
        /// </summary>
        public string Name { get; set; }
    }
}
