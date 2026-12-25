using MediaAPI_Service.Interfaces;
using MediaAPI_Utilities.Models;
using Microsoft.Extensions.Options;

namespace MediaAPI_Service.Implementations
{
    public class FileStorage : IFileStorage
    {
        // Path.GetInvalidFileNameChars() differs per operating system, so the separators are listed too.
        private static readonly char[] InvalidCharacters = [.. Path.GetInvalidFileNameChars(), '/', '\\', ':'];

        public FileStorage(IOptions<AppSettings> appSettings)
        {
            RootPath = Path.GetFullPath(appSettings.Value.Path);
            Directory.CreateDirectory(RootPath);
        }

        public string RootPath { get; }

        public bool IsValidFileName(string? fileName)
        {
            return !string.IsNullOrWhiteSpace(fileName)
                && fileName.IndexOfAny(InvalidCharacters) < 0
                // Windows drops trailing dots and spaces, so "a.txt." would become "a.txt". This also covers "." and "..".
                && !fileName.EndsWith('.')
                && !fileName.EndsWith(' ');
        }

        public async Task<string> StoreFileAsync(Stream stream, string fileName, CancellationToken cancellationToken = default)
        {
            string filePath = GetFilePath(fileName);

            // CreateNew never overwrites a file that appeared after the caller checked.
            await using var fileStream = new FileStream(filePath, FileMode.CreateNew);
            try
            {
                await stream.CopyToAsync(fileStream, cancellationToken);
            }
            catch
            {
                // Do not leave half a file behind when an upload is cancelled or fails.
                await fileStream.DisposeAsync();
                File.Delete(filePath);
                throw;
            }

            return filePath;
        }

        public bool FileExists(string fileName)
        {
            return File.Exists(GetFilePath(fileName));
        }

        public string GetFilePath(string fileName)
        {
            if (!IsValidFileName(fileName))
            {
                throw new ArgumentException("Not a valid file name.", nameof(fileName));
            }

            return Path.Combine(RootPath, fileName);
        }

        public IReadOnlyList<StoredFile> ListFiles()
        {
            return new DirectoryInfo(RootPath)
                .EnumerateFiles()
                .Select(file => new StoredFile(file.Name, file.Length, file.LastWriteTime))
                .ToList();
        }
    }
}
