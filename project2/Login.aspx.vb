' ===========================================================
' LOGIN.ASPX.VB — Code-Behind for Login Page
' ===========================================================
' This file is the "brain" behind Login.aspx.
' Every event (button click, page load) is handled here.
'
' WHAT IS A CODE-BEHIND FILE?
'   The .aspx file is the face (HTML/controls).
'   The .vb file is the logic (what happens when you interact).
'   They are linked by the "CodeFile" attribute in the @Page directive.
' ===========================================================

' Import the namespaces (libraries) we need
Imports System.Data         ' For DataTable, DataRow — used to hold query results
Imports System.Data.SqlClient ' For SqlConnection, SqlCommand — connects to SQL Server
Imports System.Security.Cryptography ' Contains the MD5 class
Imports System.Text                  ' Contains the Encoding and StringBuilder classes

' "Partial Class" means this class is split across two files:
' the designer file (.aspx) and this code-behind (.aspx.vb).
Partial Class Login
    Inherits System.Web.UI.Page ' Every Web Forms page inherits from Page


    ' -------------------------------------------------------
    ' PAGE_LOAD — runs every time this page is requested
    ' -------------------------------------------------------

    ' IsPostBack is False on the first visit (GET request).
    ' IsPostBack is True when the user clicks a button (POST).
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ' We only want to run setup code on the first load,
        ' not after every button click (postback).
        If Not IsPostBack Then
            ' Nothing special needed on first load for this page,
            ' but this is the right place to pre-fill fields,
            ' set focus, or check if user is already logged in.
        End If

    End Sub


    ' -------------------------------------------------------
    ' BTNLOGIN_CLICK — runs when the "Sign In" button is clicked
    ' -------------------------------------------------------
    Protected Sub btnLogin_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLogin.Click

        ' Step 1: Read what the user typed in the form fields.
        ' Text gives us the string value of the TextBox control.
        ' .Trim() removes extra spaces
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        ' Step 2: Try to validate the user against the database.
        ' We wrap everything in Try/Catch to handle unexpected errors
        ' (e.g., database is offline) gracefully.
        Try

            ' Call our helper function (defined below).
            ' It returns True if username + password match a record.
            ' NOTE: we hash the typed password with MD5 BEFORE comparing,
            ' because the database only ever stores the MD5 hash, never
            ' the real password.
            Dim isValid As Boolean = ValidateUser(username, password)

            If isValid Then

                ' ----------------------------------------
                ' LOGIN SUCCESSFUL
                ' ----------------------------------------

                ' Session stores data that travels with the user
                ' across multiple pages (like a shopping cart or name).
                ' Session("Username") = username stores the logged-in user's name.
                Session("Username") = username

                ' Redirect sends the browser to another page.
                Response.Redirect("Dashboard.aspx")

            Else

                ' ----------------------------------------
                ' LOGIN FAILED
                ' ----------------------------------------
                ShowMessage("Invalid username or password. Please try again.", "error")

            End If

        Catch ex As Exception
            ' If something went wrong (DB error, network issue, etc.),
            ' show a friendly message instead of a crash screen.
            ShowMessage("An error occurred: " & ex.Message, "error")
        End Try

    End Sub


    ' -------------------------------------------------------
    ' VALIDATEUSER — checks the database for matching credentials
    ' -------------------------------------------------------
    ' Returns True if a matching username+password record is found.
    ' Returns False if no match.
    '
    ' PARAMETERS:
    '   username — the username the user typed
    '   password — the password the user typed
    ' -------------------------------------------------------
    Private Function ValidateUser(ByVal username As String, ByVal password As String) As Boolean

        ' Hash the password the user typed BEFORE comparing.
        ' Both sides of the SQL comparison are hashes — they will only
        ' match if the original plain-text passwords were identical.
        Dim hashedPassword As String = HashMD5(password)

        ' Retrieve the connection string from Web.config.
        ' Storing it in Web.config (not hardcoded here) is best practice —
        ' easy to change without touching code.
        Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString

        ' SQL query uses parameters (@Username, @Password) — NEVER
        ' concatenate user input directly into SQL. That causes SQL Injection attacks.
        ' Parameters are automatically escaped by the database driver.
        Dim query As String = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password"

        ' "Using" automatically closes and disposes the connection
        ' even if an exception occurs — prevents resource leaks.
        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)

                ' Add parameters: replace @Username placeholder with the actual value.
                ' SqlDbType.NVarChar tells SQL Server the data type.
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = hashedPassword

                conn.Open() ' Open the connection to SQL Server

                ' ExecuteScalar() returns a single value (the COUNT).
                ' Convert.ToInt32 turns it from Object to Integer.
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                ' If count > 0, at least one matching row was found = valid login.
                Return count > 0

            End Using
        End Using

    End Function


    ' -------------------------------------------------------
    ' HASHMD5 — converts a plain string into a 32-char MD5 hash
    ' -------------------------------------------------------
    ' MD5 is built into .NET (System.Security.Cryptography) — no
    ' extra package needed.
    '
    ' HOW MD5 WORKS:
    '   Plain text "admin123" -> MD5 hash -> "0192023a7bbd73250516f069df18b500"
    '   The hash is always 32 hex characters long.
    '   It is ONE-WAY: you cannot reverse a hash back to the password.
    '   To verify a login, we hash what the user typed and compare
    '   that hash to the one stored in the database.
    '
    ' Shared means other classes (e.g. Register.aspx.vb) can call
    ' this as Login.HashMD5("text") without creating a Login object.
    Public Shared Function HashMD5(ByVal input As String) As String

        Using md5 As MD5 = MD5.Create()

            ' Step 1: Convert the string to bytes (UTF8 = standard encoding)
            Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(input)

            ' Step 2: Compute the hash — returns a 16-byte array
            Dim hashBytes As Byte() = md5.ComputeHash(inputBytes)

            ' Step 3: Convert each byte to a 2-character hex string.
            '   x2 = lowercase hex, always 2 digits (e.g. "0a" not "a")
            '   16 bytes x 2 chars each = 32-character result
            Dim sb As New StringBuilder()
            For Each b As Byte In hashBytes
                sb.Append(b.ToString("x2"))
            Next

            Return sb.ToString() ' e.g. "0192023a7bbd73250516f069df18b500"

        End Using

    End Function


    ' -------------------------------------------------------
    ' SHOWMESSAGE — helper to display feedback to the user
    ' -------------------------------------------------------
    ' messageType: "error" = red, "success" = green
    Private Sub ShowMessage(ByVal message As String, ByVal messageType As String)
        lblMessage.Text = message
        lblMessage.Visible = True

        ' Apply CSS class based on type for colour styling
        If messageType = "error" Then
            lblMessage.CssClass = "message-label error"
        Else
            lblMessage.CssClass = "message-label success"
        End If
    End Sub

End Class