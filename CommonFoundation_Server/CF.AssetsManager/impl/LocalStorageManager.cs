using Microsoft.Extensions.Options;
using System.IO;
using System.Threading.Tasks;

namespace CF.AssetsManager
{
    /// <summary>
    /// The local storage manager.
    /// </summary>
    public class LocalStorageManager : IStorageManager
    {
        /// <summary>
        /// The path separater character.
        /// </summary>
        const char PATH_SEPARATER = '/';

        private readonly LocalStorageSettings _settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="LocalStorageManager"/> class.
        /// </summary>
        /// <param name="optionsAccessor">The configuration options accessor.</param>
        public LocalStorageManager(IOptions<LocalStorageSettings> optionsAccessor)
        {
            _settings = optionsAccessor.Value;
        }

        /// <summary>
        /// Stores the file.
        /// </summary>
        /// <param name="path">The path of file including file name.</param>
        /// <param name="stream">The file stream.</param>
        /// <returns>A Task of boolean result containing success or failure.</returns>
        public async Task<bool> StoreFile(string path, Stream stream)
        {
            try
            {
                var completePath = $"{_settings.LocalStoragePath}{Path.DirectorySeparatorChar}{path.Replace(PATH_SEPARATER, Path.DirectorySeparatorChar)}";

                var info = new DirectoryInfo(Path.GetDirectoryName(completePath));
                if (!info.Exists) info.Create();

                using var outputStream = new FileStream(completePath, FileMode.Create);

                stream.Seek(0, SeekOrigin.Begin);
                await stream.CopyToAsync(outputStream);

                return true;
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
                var completePath = $"{_settings.LocalStoragePath}{Path.DirectorySeparatorChar}{path.Replace(PATH_SEPARATER, Path.DirectorySeparatorChar)}";
                await Task.Run(() => File.Delete(completePath));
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
        /// <param name="fileName">The file name with extension.</param>
        /// <returns>A string.</returns>
        public string BuildFilePath(string folderName, string fileName)
        {
            return $"{folderName}{PATH_SEPARATER}{fileName}";
        }

        /// <summary>
        /// Extracts the file's unique identifier as integer from file path.
        /// Returns 0 if no id found in file path.
        /// </summary>
        /// <param name="filePath">The file path including file name and its extension.</param>
        /// <returns>An integer.</returns>
        public int GetFileId(string filePath)
        {
            return int.TryParse(filePath.Split(PATH_SEPARATER)[^1].Split('.')[0], out int id) ? id : 0;
        }
    }
}
