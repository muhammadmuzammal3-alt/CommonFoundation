using CF.Shared.Models.Constants;

namespace CF.Shared.Models
{
    /// <summary>
    /// The generic response.
    /// </summary>
    public class GenericResponse<T>
    {
        /// <summary>
        /// Gets or sets the items.
        /// </summary>
        public T Items { get; set; }

        /// <summary>
        /// Gets or sets the type.
        /// </summary>
        public int? Type { get; set; }

        /// <summary>
        /// Gets or sets the key.
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Gets or sets the count.
        /// </summary>
        public int? Count { get; set; }

        /// <summary>
        /// Gets a value indicating whether result has no error.
        /// </summary>
        public bool HasNoError => Type == null || Type != MessageConstants.Error;
    }
}
