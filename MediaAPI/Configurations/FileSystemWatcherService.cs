using MediaAPI_Service.Interfaces;

namespace MediaAPI.Configurations
{
    /// <summary>Logs every file that is added to, changed in or removed from the media folder.</summary>
    public sealed class FileSystemWatcherService : IHostedService, IDisposable
    {
        private readonly FileSystemWatcher _watcher;
        private readonly ILogger<FileSystemWatcherService> _logger;

        public FileSystemWatcherService(IFileStorage fileStorage, ILogger<FileSystemWatcherService> logger)
        {
            _logger = logger;
            _watcher = new FileSystemWatcher(fileStorage.RootPath)
            {
                IncludeSubdirectories = false,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
            };

            _watcher.Created += (_, e) => _logger.LogInformation("File created: {FileName}", e.Name);
            _watcher.Changed += (_, e) => _logger.LogInformation("File changed: {FileName}", e.Name);
            _watcher.Deleted += (_, e) => _logger.LogInformation("File deleted: {FileName}", e.Name);
            _watcher.Error += (_, e) => _logger.LogError(e.GetException(), "The media folder watcher failed");
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _watcher.EnableRaisingEvents = true;
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _watcher.EnableRaisingEvents = false;
            return Task.CompletedTask;
        }

        public void Dispose() => _watcher.Dispose();
    }
}
