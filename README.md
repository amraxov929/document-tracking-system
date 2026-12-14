# Evrak Takip Sistemi (Document Tracking System)

A web application for storing and tracking documents, built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core** and **SQL Server**. Users register, upload their documents (PDF, Office files, images), tag and search them, and move them to an archive. An administrator sees statistics, all users and all documents.

Built as a university course project. The user interface is in Turkish.

## Features

**User**
- Register and log in (session-based)
- Upload a document with title, description and tags
- List own documents with search (title, tags), file type filter (PDF, image, Office, other) and sorting (title, date)
- View, edit and delete documents
- Archive and restore documents; separate archive page

**Administrator**
- Dashboard with total documents and users, latest registered users
- Delete users (together with their documents)
- List all documents with their owners

## Tech stack

| Layer | Technology |
|---|---|
| Web | ASP.NET Core MVC, Razor views, Bootstrap |
| Data | Entity Framework Core 8 (code-first migrations) |
| Database | SQL Server / LocalDB |
| Session | ASP.NET Core session middleware |

## Project structure

```
Controllers/   AccountController (login, register), DocumentsController, AdminController
Models/        Document, User, Data/ApplicationDbContext
Migrations/    EF Core migrations (initial setup, archive flag, users table, owner id)
Views/         Razor views for each controller
wwwroot/       CSS and the uploads/ folder for uploaded files
```

## Running

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download) and SQL Server LocalDB (installed with Visual Studio) or any SQL Server instance.

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef database update                # creates the EvrakTakipDb database
dotnet run
```

Then open the URL printed in the console. The connection string is in `appsettings.json` (LocalDB by default); change it there for another SQL Server.

The administrator account is fixed in `AccountController`: user `admin`, password `admin123`. Normal users sign up on the register page.

## Known limitations

This is a classroom project and is not meant for production use:

- Passwords are stored in plain text, and the admin account is hard-coded.
- The details, edit, delete and archive actions do not check that the document belongs to the logged-in user, and `Admin/DeleteUser` does not check the admin role.
- Uploaded files are stored in `wwwroot/uploads` under a name built from the document title, so they are publicly reachable by URL, and two documents with the same title overwrite each other's file. The file type is not restricted.

## License

MIT
