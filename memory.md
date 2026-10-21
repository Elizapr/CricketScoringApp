# Project Memory

This file records important decisions and interactions so future agents can continue the project consistently. Update it whenever a decision is made or something important is learned.

## Project Context

- This is a student project for a .NET 10.0 course.
- The application is an ASP.NET Core MVC BookStore application.
- The project should remain simple and readable for students.
- SQLite is the data store.
- The SQLite database file is stored under `db/musicstore.db`.
- The project uses the normal single-directory MVC layout.
- Database entities belong under `Data/Entities/`.
- The EF Core `DbContext` is under `Data/`.
- Future application services should be grouped under `Services/` by major area, such as Payments, Google, or Store.

## Roles

The project will support three conceptual roles:

- `anonymous`: a visitor who is not authenticated.
- `member`: an authenticated customer.
- `admin`: an authenticated administrator.

No role policies, seed accounts, or admin workflows have been implemented unless explicitly described in the source code. Do not add role behavior implicitly.

## Authentication Decisions

- A custom account implementation was chosen instead of full ASP.NET Core Identity because the application is a small student MVC project and did not already contain Identity dependencies or schema.
- Cookie authentication is configured using the default cookie authentication scheme.
- The middleware order is routing, authentication, authorization, then endpoint mapping.
- `AccountController` owns Login, Register, Logout, and AccessDenied actions.
- Login and registration are anonymous actions.
- Logout is POST-only and protected with antiforgery validation.
- Local return URLs are allowed only when `Url.IsLocalUrl` accepts them.
- Passwords are stored only as salted framework password hashes using `PasswordHasher<Account>`.
- Login uses email as the identifier and normalized email lookup.
- Authentication claims include name identifier, display name, given name, surname, and email.
- The authenticated display name is the registered first name and last name.

## Registration Decisions

- Registration fields are FirstName, LastName, Email, Password, and ConfirmPassword.
- FirstName and LastName are required and limited to 100 characters.
- Email is required and validated as an email address.
- Password must be at least 8 characters.
- `RegisterViewModel` implements `IValidatableObject` to verify that Password and ConfirmPassword match.
- Registration views use MVC tag helpers and the existing jQuery Validate plus unobtrusive validation scripts.
- Bootstrap `invalid-feedback` and `is-invalid` styling is used for validation messages and invalid inputs.
- The registration view was user-edited to use `asp-validation-summary="All"` and `autocomplete="off"`; preserve those choices unless the user requests otherwise.

## Database Decisions

- `MusicStoreDbContext` is the existing EF Core context and must remain the context used for SQLite.
- Account fields are configured with required constraints and a unique normalized email index.
- EF Core migrations are stored under `Migrations/`.
- The account migration was created and applied before the FirstName and LastName change.
- A second migration named `AddAccountNames` was created and applied to add FirstName and LastName to the existing SQLite database.
- Generated migration and snapshot files should normally be created with EF tooling rather than hand-written.

## File System Decision

- `Common/FileSystemHelper.cs` resolves the database location from `AppContext.BaseDirectory`.
- A path construction using `..` segments caused a path-length problem in this deep project directory and was rejected.
- The current implementation walks three `DirectoryInfo.Parent` levels with an explicit null check, then combines the resolved directory with `db` and the database filename.
- The helper was verified with `dotnet build --configuration Release` and the build completed with zero warnings.

## Validation History

- Release builds have been used because a Debug build was once blocked by a locked `BookStore.pdb` file.
- The final Release build after the FileSystemHelper fix succeeded with zero warnings.
- Earlier warnings in `FileSystemHelper` were CS8602 nullable parent warnings and have been fixed.

## How To Update This File

Add a dated or clearly labeled entry when:

- a new architectural or implementation decision is made;
- a database entity, field, migration, or relationship changes;
- authentication, authorization, or role behavior changes;
- a user preference or repository convention is discovered;
- a bug, workaround, or validation constraint is important for future work.

Keep entries concise and explain both what was decided and why.
