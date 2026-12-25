using MediaAPI_Utilities.Models;

namespace MediaAPI_Service.Interfaces
{
    public interface IFileStorage
    {
        /// <summary>The full path of the folder the files are kept in.</summary>
        string RootPath { get; }

        /// <summary>True for a plain file name; false for anything that contains a folder or a drive.</summary>
        bool IsValidFileName(string? fileName);

        Task<string> StoreFileAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);

        bool FileExists(string fileName);

        string GetFilePath(string fileName);

        IReadOnlyList<StoredFile> ListFiles();
    }
}
