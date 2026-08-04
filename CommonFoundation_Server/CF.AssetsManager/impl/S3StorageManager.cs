using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;
using System.IO;
using System.Threading.Tasks;

namespace CF.AssetsManager
{
    /// <summary>
    /// The amazon S3 bucket storage manager.
    /// </summary>
    public class S3StorageManager : IStorageManager
    {
        /// <summary>
        /// The path separater character.
        /// </summary>
        const char PATH_SEPARATER = '/';

        private readonly S3StorageSettings _settings;
        private readonly AmazonS3Client _client;

        /// <summary>
        /// Initializes a new instance of the <see cref="S3StorageManager"/> class.
        /// </summary>
        /// <param name="optionsAccessor">The configuration options accessor.</param>
        public S3StorageManager(IOptions<S3StorageSettings> optionsAccessor)
        {
            _settings = optionsAccessor.Value;

            var awsKey = _settings.AwsKey;
            var awsSecretKey = _settings.AwsSecretKey;
            var bucketRegion = Amazon.RegionEndpoint.USEast2;

            _client = new AmazonS3Client(awsKey, awsSecretKey, bucketRegion);
        }

        /// <summary>
        /// Stores the file.
        /// </summary>
        /// <param name="path">The path of file.</param>
        /// <param name="stream">The file stream.</param>
        /// <returns>A Task of boolean result containing success or failure.</returns>
        public async Task<bool> StoreFile(string path, Stream stream)
        {
            try
            {
                var request = new PutObjectRequest
                {
                    BucketName = _settings.BucketName,

                    //request.ContentType = "image/jpeg";
                    InputStream = stream,

                    // key will be the name of the file in the bucket
                    Key = path,

                    // public readable
                    CannedACL = S3CannedACL.PublicRead
                };

                var response = await _client.PutObjectAsync(request);

                return response.HttpStatusCode == System.Net.HttpStatusCode.OK;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Gets the file url.
        /// </summary>
        /// <param name="path">The path of file including file name.</param>
        /// <returns>A string containing file url.</returns>
        public string GetFileUrl(string path)
        {
            return $"{_settings.UrlPrefix}{PATH_SEPARATER}{path}";
        }

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="path">The path of file including file name.</param>
        /// <returns>A Task.</returns>
        public async Task RemoveFile(string path)
        {
            try
            {
                var request = new DeleteObjectRequest
                {
                    BucketName = _settings.BucketName,
                    Key = path
                };

                await _client.DeleteObjectAsync(request);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Builds the file path.
        /// </summary>
        /// <param name="folderName">The folder name.</param>
        /// <param name="fileName">The file name.</param>
        /// <returns>A string.</returns>
        public string BuildFilePath(string folderName, string fileName)
        {
            return $"{folderName}{PATH_SEPARATER}{fileName}";
        }

        /// <summary>
        /// Extracts the file's unique identifier as integer from file path.
        /// Returns 0 if no id found in file path.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>An integer.</returns>
        public int GetFileId(string filePath)
        {
            return int.TryParse(filePath.Split(PATH_SEPARATER)[^1].Split('.')[0], out int id) ? id : 0;
        }
    }
}
