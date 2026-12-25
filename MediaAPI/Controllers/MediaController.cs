using MediaAPI_Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MediaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MediaController : ControllerBase
    {
        private const long MaxFileSize = 500L * 1024 * 1024; // 500 MB
        private const long MaxRequestSize = 2 * MaxFileSize;

        private readonly IFileStorage _fileStorage;

        public MediaController(IFileStorage fileStorage)
        {
            _fileStorage = fileStorage;
        }

        // Without these two attributes ASP.NET Core rejects anything over about 30 MB
        // before the 500 MB check below is ever reached.
        [HttpPost("upload")]
        [RequestSizeLimit(MaxRequestSize)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestSize)]
        public async Task<IActionResult> UploadFile(List<IFormFile> files, CancellationToken cancellationToken)
        {
            if (files == null || files.Count == 0)
            {
                return BadRequest("Invalid file");
            }

            // Check everything first, so a problem with one file never leaves half an upload behind.
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in files)
            {
                if (!_fileStorage.IsValidFileName(file.FileName))
                {
                    return BadRequest("A file has an invalid name");
                }

                if (file.Length > MaxFileSize)
                {
                    return BadRequest($"{file.FileName} file size exceeds the limit");
                }

                if (!names.Add(file.FileName) || _fileStorage.FileExists(file.FileName))
                {
                    return Conflict($"{file.FileName} file already exists");
                }
            }

            foreach (var file in files)
            {
                await using var stream = file.OpenReadStream();
                await _fileStorage.StoreFileAsync(stream, file.FileName, cancellationToken);
            }

            return Ok("File uploaded successfully");
        }

        [HttpGet("list")]
        public IActionResult ListFiles()
        {
            return Ok(_fileStorage.ListFiles());
        }
    }
}
