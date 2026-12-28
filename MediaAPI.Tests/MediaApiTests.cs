using System.Net;
using System.Net.Http.Json;
using System.Text;
using MediaAPI_Service.Implementations;
using MediaAPI_Utilities.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace MediaAPI.Tests;

[TestClass]
public class MediaApiTests
{
    private string _folder = null!;
    private WebApplicationFactory<Program> _factory = null!;
    private HttpClient _client = null!;

    [TestInitialize]
    public void Start()
    {
        _folder = Path.Combine(Path.GetTempPath(), "media-api-tests-" + Guid.NewGuid().ToString("N"));
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("AppSettings:Path", _folder));
        _client = _factory.CreateClient();
    }

    [TestCleanup]
    public void Stop()
    {
        _client.Dispose();
        _factory.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    [TestMethod]
    public async Task Upload_StoresTheFileAndListsIt()
    {
        var response = await Upload(("hello.txt", "hello"));

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("hello", await File.ReadAllTextAsync(Path.Combine(_folder, "hello.txt")));

        var files = await _client.GetFromJsonAsync<List<StoredFile>>("/media/list");
        Assert.AreEqual(1, files!.Count);
        Assert.AreEqual("hello.txt", files[0].Name);
        Assert.AreEqual(5, files[0].Size);
    }

    [TestMethod]
    public async Task Upload_DoesNotOverwriteAnExistingFile()
    {
        await Upload(("same.txt", "first"));

        var response = await Upload(("same.txt", "second"));

        Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode);
        Assert.AreEqual("first", await File.ReadAllTextAsync(Path.Combine(_folder, "same.txt")));
    }

    [TestMethod]
    public async Task Upload_StoresNothingWhenOneFileIsRejected()
    {
        await Upload(("taken.txt", "x"));

        await Upload(("new.txt", "y"), ("taken.txt", "z"));

        Assert.IsFalse(File.Exists(Path.Combine(_folder, "new.txt")));
    }

    [TestMethod]
    [DataRow("../escape.txt")]
    [DataRow("..\\escape.txt")]
    [DataRow("C:\\escape.txt")]
    public async Task Upload_RejectsNamesThatLeaveTheFolder(string fileName)
    {
        var response = await Upload((fileName, "x"));

        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.AreEqual(0, Directory.GetFiles(_folder).Length);
        Assert.IsFalse(File.Exists(Path.Combine(_folder, "..", "escape.txt")));
    }

    [TestMethod]
    [DataRow("photo.jpg", true)]
    [DataRow("my photo (1).jpg", true)]
    [DataRow("", false)]
    [DataRow(null, false)]
    [DataRow("..", false)]
    [DataRow("a/b.txt", false)]
    [DataRow("a.txt.", false)]
    public void IsValidFileName_AcceptsOnlyPlainNames(string? fileName, bool expected)
    {
        var storage = new FileStorage(Options.Create(new AppSettings { Path = _folder }));

        Assert.AreEqual(expected, storage.IsValidFileName(fileName));
    }

    private Task<HttpResponseMessage> Upload(params (string Name, string Text)[] files)
    {
        var form = new MultipartFormDataContent();
        foreach (var (name, text) in files)
        {
            form.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(text)), "files", name);
        }

        return _client.PostAsync("/media/upload", form);
    }
}
