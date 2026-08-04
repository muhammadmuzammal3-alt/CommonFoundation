using System.IO;
using System.Threading.Tasks;

namespace CF.AssetsManager
{
    /// <summary>
    /// The storage manager interface.
    /// </summary>
    public interface IStorageManager
    {
        /// <summary>
        /// Stores the file.
        /// </summary>
        /// <param name="path">The path of file including filename.</param>
        /// <param name="stream">The file stream.</param>
        /// <returns>A Task of boolean result containing success or failure.</returns>
        Task<bool> StoreFile(string path, Stream stream);

        /// <summary>
        /// Gets the file url.
        /// </summary>
        /// <param name="path">The path of file including file name.</param>
        /// <returns>A string containing file url.</returns>
        string GetFileUrl(string path);

        /// <summary>
        /// Removes the file.
        /// </summary>
        /// <param name="path">The path of file including file name.</param>
        /// <returns>A Task.</returns>
        Task RemoveFile(string path);

        /// <summary>
        /// Builds the file path.
        /// </summary>
        /// <param name="folderName">The folder name.</param>
        /// <param name="fileName">The file name.</param>
        /// <returns>A string.</returns>
        string BuildFilePath(string folderName, string fileName);

        /// <summary>
        /// Extracts the file unique identifier as integer from file path.
        /// Returns 0 if no id found in file path.
        /// </summary>
        /// <param name="filePath">The file path including file name and its extension.</param>
        /// <returns>An integer.</returns>
        int GetFileId(string filePath);
    }
}
