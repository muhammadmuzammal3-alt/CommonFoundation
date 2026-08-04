namespace CF.TransactionServer.Api.Models
{
    /// <summary>
    /// The product model.
    /// </summary>
    public class ProductModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ProductModel"/> class.
        /// </summary>
        /// <param name="apsOnlineCode">The aps online code.</param>
        /// <param name="grDesc">The gr desc.</param>
        public ProductModel(string apsOnlineCode, string grDesc)
        {
            Id = apsOnlineCode;
            Name = grDesc;
        }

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
