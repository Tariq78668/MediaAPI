using MediaAPI.Configurations;
using MediaAPI_Service.Implementations;
using MediaAPI_Service.Interfaces;
using MediaAPI_Utilities.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddOptions<AppSettings>()
    .BindConfiguration(nameof(AppSettings))
    .Validate(settings => !string.IsNullOrWhiteSpace(settings.Path), "AppSettings:Path must be set")
    // A relative path is relative to the project folder, so the app runs from any clone.
    .PostConfigure<IHostEnvironment>((settings, environment) =>
    {
        if (!string.IsNullOrWhiteSpace(settings.Path))
        {
            settings.Path = Path.GetFullPath(settings.Path, environment.ContentRootPath);
        }
    })
    .ValidateOnStart();

builder.Services.AddSingleton<IFileStorage, FileStorage>();
builder.Services.AddHostedService<FileSystemWatcherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Lets the test project start the app.
public partial class Program;
