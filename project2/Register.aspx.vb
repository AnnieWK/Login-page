' ===========================================================
' REGISTER.ASPX.VB — Code-Behind for Registration Page
' ===========================================================
' Handles: checking for duplicate usernames, hashing the new
' password with MD5, inserting new user records into the
' database, and redirecting on success.
'
' Uses the same HashMD5 function defined in Login.aspx.vb.
' It is marked Shared there, so we can call it as
' Login.HashMD5("password") without creating a Login object.
' ===========================================================

Imports System.Data
Imports System.Data.SqlClient

Partial Class Register
    Inherits System.Web.UI.Page


    ' -------------------------------------------------------
    ' PAGE_LOAD
    ' -------------------------------------------------------
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        ' Nothing special needed on first load.
        ' Page_Load always runs before any button click handler.
    End Sub


    ' -------------------------------------------------------
    ' BTNREGISTER_CLICK — runs when "Create Account" is clicked
    ' -------------------------------------------------------
    Protected Sub btnRegister_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnRegister.Click

        ' ASP.NET validators run automatically before this handler.
        ' Page.IsValid is False if any validator failed (e.g., empty field,
        ' password mismatch). We must check this to be safe, even though
        ' validators already show error messages on screen.
        If Not Page.IsValid Then
            Return ' Stop here; validators have already shown the errors
        End If

        ' Read values from the form
        Dim fullName As String = txtFullName.Text.Trim()
        Dim email As String = txtEmail.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        Try

            ' -------------------------------------------------------
            ' STEP 1: Check if the username is already taken
            ' -------------------------------------------------------
            If UsernameExists(username) Then
                ShowMessage("That username is already taken. Please choose another.", "error")
                Return ' Stop here, don't insert
            End If

            ' -------------------------------------------------------
            ' STEP 2: Check if the email is already registered
            ' -------------------------------------------------------
            If EmailExists(email) Then
                ShowMessage("That email address is already registered.", "error")
                Return
            End If

            ' -------------------------------------------------------
            ' STEP 3: Hash the password, then insert the new user
            ' -------------------------------------------------------
            ' Plain:  "MyPassword123"
            ' Hashed: "a1b2c3d4e5f6..." (32 hex chars)
            '
            ' The hash is what gets saved to the database.
            ' The plain password is NEVER stored anywhere.
            Dim hashedPassword As String = Login.HashMD5(password)

            Dim success As Boolean = InsertUser(fullName, email, username, hashedPassword)

            If success Then
                ' Registration worked! Show success message and
                ' redirect to the login page after a moment.
                ShowMessage("Account created successfully! Redirecting to login...", "success")

                ' JavaScript redirect after 2 seconds gives the user time to read the message.
                ' ClientScript.RegisterStartupScript injects JS into the page's HTML.
                ClientScript.RegisterStartupScript(
                    Me.GetType(),
                    "redirect",
                    "setTimeout(function(){ window.location='Login.aspx'; }, 2000);",
                    True)
            Else
                ShowMessage("Registration failed. Please try again.", "error")
            End If

        Catch ex As Exception
            ShowMessage("An error occurred: " & ex.Message, "error")
        End Try

    End Sub


    ' -------------------------------------------------------
    ' USERNAMEEXISTS — checks if a username is already in use
    ' -------------------------------------------------------
    Private Function UsernameExists(ByVal username As String) As Boolean

        Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString
        Dim query As String = "SELECT COUNT(*) FROM Users WHERE Username = @Username"

        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using

    End Function


    ' -------------------------------------------------------
    ' EMAILEXISTS — checks if an email is already registered
    ' -------------------------------------------------------
    Private Function EmailExists(ByVal email As String) As Boolean

        Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString
        Dim query As String = "SELECT COUNT(*) FROM Users WHERE Email = @Email"

        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email
                conn.Open()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        End Using

    End Function


    ' -------------------------------------------------------
    ' INSERTUSER — adds a new user record to the database
    ' -------------------------------------------------------
    ' Returns True if the INSERT worked (1 row affected).
    ' hashedPassword must already be MD5-hashed before calling this —
    ' this function never hashes anything itself, it just saves
    ' whatever string it is given.
    Private Function InsertUser(ByVal fullName As String,
                                ByVal email As String,
                                ByVal username As String,
                                ByVal hashedPassword As String) As Boolean

        Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString

        ' INSERT INTO adds a new row.
        ' GETDATE() is a SQL Server function that returns the current date/time.
        Dim query As String =
            "INSERT INTO Users (FullName, Email, Username, Password, CreatedDate) " &
            "VALUES (@FullName, @Email, @Username, @Password, GETDATE())"

        Using conn As New SqlConnection(connString)
            Using cmd As New SqlCommand(query, conn)

                ' Add all four parameters to prevent SQL injection
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = hashedPassword

                conn.Open()

                ' ExecuteNonQuery() runs INSERT/UPDATE/DELETE and returns
                ' the number of rows affected. 1 means success.
                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                Return rowsAffected = 1

            End Using
        End Using

    End Function


    ' -------------------------------------------------------
    ' SHOWMESSAGE — same helper as in Login.aspx.vb
    ' -------------------------------------------------------
    Private Sub ShowMessage(ByVal message As String, ByVal messageType As String)
        lblMessage.Text = message
        lblMessage.Visible = True

        If messageType = "error" Then
            lblMessage.CssClass = "message-label error"
        Else
            lblMessage.CssClass = "message-label success"
        End If
    End Sub

End Class