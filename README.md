# LoginApp: ASP.NET Web Forms login system (VB.NET)

A small user-authentication demo built with **VB.NET and ASP.NET Web Forms** on **SQL Server (LocalDB)**.
Users can register, log in, see a dashboard, and view the list of registered users.

> Coursework / learning project. See "Known limitations" before reusing any of it.

## Features

- **Register** with full name, email, username and password (duplicate username and email checks).
- **Login** with session-based access; the dashboard and user list redirect to login when there is no session.
- **Dashboard** with a welcome message and logout (clears and abandons the session).
- **View users** page listing registered accounts, with search.
- **Parameterised SQL queries** throughout (no string-built SQL), which protects against SQL injection.

## Tech stack

- VB.NET, ASP.NET Web Forms, .NET Framework 4.8
- SQL Server LocalDB (`LoginAppDB`)
- Visual Studio (solution file: `project2/project2.slnx`)

## Getting started

1. Open `project2/project2.slnx` in Visual Studio.
2. Create the database: run `database/schema.sql` in SQL Server Management Studio against `(localdb)\MSSQLLocalDB`.
3. The connection string in `Web.config` uses Windows Integrated Security, so no password is needed.
4. Press F5. The start page is `Login.aspx`.
5. Register a new user, then log in.

`project2/UpdatedPasswordsToMD5.sql` is a one-off helper from when the app moved from plain-text to hashed passwords.
It contains a demo `admin` test account (password `admin123`). **Change it or delete the account before any real use.**

## Known limitations

- **Passwords are hashed with unsalted MD5.** MD5 is fast and easy to crack, so it is not suitable for real
  password storage. Production code should use a slow, salted algorithm such as bcrypt, Argon2 or PBKDF2
  (for example via ASP.NET Identity). This project shows the login flow, not production-grade security.
- Sessions use the default ASP.NET session cookie; there is no roles system or account lockout.
- Any logged-in user can open the user list; there is no admin-only restriction.
- `Web.config` has `debug="true"` and should be changed for any deployment.
