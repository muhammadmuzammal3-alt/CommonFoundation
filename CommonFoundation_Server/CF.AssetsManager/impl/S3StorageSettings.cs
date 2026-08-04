
namespace CF.AssetsManager
{
    /// <summary>
    /// The s3 storage options.
    /// </summary>
    public class S3StorageSettings : StorageSettings
    {
        /// <summary>
        /// Gets or sets the aws key.
        /// </summary>
        public string AwsKey { get; set; }

        /// <summary>
        /// Gets or sets the aws secret key.
        /// </summary>
        public string AwsSecretKey { get; set; }

        /// <summary>
        /// Gets or sets the bucket name.
        /// </summary>
        public string BucketName { get; set; }
    }
}
