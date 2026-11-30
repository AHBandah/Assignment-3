# Student Book Corner — CPIS-358 Assignment 3

A student textbook listing website using ASP.NET Core MVC, C#, Razor HTML, CSS, JavaScript, Entity Framework Core and SQLite.

## Run the project

Install the .NET 8 SDK. Open this folder in Visual Studio Code (Mac or Windows), then use its terminal:

```sh
dotnet restore
dotnet run --urls http://localhost:5050
```

Open http://localhost:5050 in a browser. The SQLite database (`bookcorner.db`) is created automatically on the first run. No database server is needed. To stop the app, press Ctrl+C. The local database is not committed to GitHub; the application creates a new database for each installation.

## Assignment 3 features

| Requirement | Implementation |
| --- | --- |
| Form processing | Signup, login and book forms with POST actions and server-side validation |
| Insert | Add Book saves a listing to SQLite |
| Retrieve | Books and Details read database records |
| Update | Edit Book updates a listing |
| Delete | Delete Book removes a listing after confirmation |
| Search | Search by title or author and filter by subject |
| Cookies | Account saves, reads and clears a subject preference for 15 days |
| Sessions | Login stores student ID and name; logout clears them; idle timeout is 5 minutes |
| Master page | Views/Shared/_Layout.cshtml contains common navigation, logo image map and footer |
| JavaScript | Embedded script adds a benefit; external script switches images/text and validates signup |

## Demonstration checklist

1. Open Signup and create a test account using a fictional email and password (8 characters or more).
2. Login. Check that the navigation displays your name.
3. Open Books and add a book, e.g. Web Programming, Test Author, Programming, 50 SAR.
4. View its details, edit the price, search for its title, then delete it.
5. In Account, save a preferred subject. Reload the page and check that the cookie value remains. Open Books to see the preference applied. Use Show all to reset the filter for that visit.
6. Visit other pages and check that your name stays visible. Logout and check Account again: the session shows Guest but the preference cookie remains. Try adding a book while logged out; the app redirects to Login.
7. On Home, try changing the picture and adding a benefit; click the logo to visit About Us.

Each student should make their own actual contributions to the repository and take a screenshot of their GitHub contribution calendar for the Word report. Keep the repository public as required. GitHub stores the source code; GitHub Pages does not run ASP.NET server code. Do not upload personal accounts, passwords, or your local database.

This classroom project is intended for local demonstration, not production deployment.
