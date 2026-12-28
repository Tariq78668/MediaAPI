# MediaAPI

A small ASP.NET Core API for uploading files to a folder and listing what is there.

| Method | Address         | What it does                                            |
| ------ | --------------- | ------------------------------------------------------- |
| POST   | `/media/upload` | Stores one or more files (form field `files`)           |
| GET    | `/media/list`   | Lists the stored files with their size and last change  |

An upload is all or nothing: if one file is too large (over 500 MB), has an invalid name or
already exists, nothing from that request is stored.

## Run it

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```
dotnet run --project MediaAPI
```

Then open http://localhost:5146/swagger.

Files go to `MediaAPI/Files` by default. Change `AppSettings:Path` in `appsettings.json` to use
another folder; a relative path starts at the `MediaAPI` project folder.

The API has no login, so do not put it on the public internet as it is.

## Test it

```
dotnet test
```

## Layout

- `MediaAPI`: the web API and the watcher that logs changes in the folder
- `MediaAPI_Service`: reading and writing files
- `MediaAPI_Utilities`: settings and shared models
- `MediaAPI.Tests`: tests
