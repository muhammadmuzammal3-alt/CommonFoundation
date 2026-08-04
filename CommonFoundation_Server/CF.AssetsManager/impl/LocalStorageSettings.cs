
namespace CF.AssetsManager
{
    /// <summary>
    /// The local storage options.
    /// </summary>
    public class LocalStorageSettings : StorageSettings
    {
        /// <summary>
        /// Gets or sets the bucket name.
        /// </summary>
        public string LocalStoragePath { get; set; }
    }
}
