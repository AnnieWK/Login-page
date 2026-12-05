' ===========================================================
' VIEWUSERS.ASPX.VB — Search, Edit, Delete users
' ===========================================================
' This file handles four operations:
' 1. LOAD   — fetch and display all users
' 2. SEARCH — filter users by name/email/username
' 3. EDIT   — update a user's full name and email
' 4. DELETE — remove a user from the database
' ===========================================================

Imports System.Data
Imports System.Data.SqlClient

Partial Class ViewUsers
    Inherits System.Web.UI.Page

    ' -------------------------------------------------------
    ' PAGE_LOAD
    ' -------------------------------------------------------
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ' Redirect to login if session has expired
        If Session("Username") Is Nothing Then
            Response.Redirect("Login.aspx")
        End If

        ' Load data only on first visit.
        ' On postbacks (search/edit/delete clicks) we reload
        ' manually inside each handler so we control the data.
        If Not IsPostBack Then
            LoadUsers("") ' Empty string = no filter = show all
        End If

    End Sub

    ' -------------------------------------------------------
    ' LOADUSERS — fetches users from DB and binds to GridView
    ' -------------------------------------------------------
    ' searchTerm: if empty, loads all users.
    '             if provided, filters by name/email/username.
    Private Sub LoadUsers(ByVal searchTerm As String)

        Try
            Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString

            Dim query As String

            If searchTerm = "" Then
                ' No filter — get all users
                query = "SELECT UserID, FullName, Email, Username, CreatedDate " &
                        "FROM Users ORDER BY CreatedDate DESC"
            Else
                ' Filter using LIKE — % is a wildcard meaning "any characters".
                ' So LIKE '%john%' matches "John Smith", "johnny", etc.
                ' We search across three columns using OR.
                query = "SELECT UserID, FullName, Email, Username, CreatedDate " &
                        "FROM Users " &
                        "WHERE FullName LIKE @Search " &
                        " OR Email    LIKE @Search " &
                        " OR Username LIKE @Search " &
                        "ORDER BY CreatedDate DESC"
            End If

            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)

                    ' Only add the parameter if we are searching
                    If searchTerm <> "" Then
                        ' Wrap searchTerm with % wildcards on both sides
                        cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = "%" & searchTerm & "%"
                    End If

                    conn.Open()

                    ' SqlDataAdapter fills a DataTable with all returned rows
                    Dim adapter As New SqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    ' Bind DataTable to GridView
                    gvUsers.DataSource = dt
                    gvUsers.DataBind()

                    ' Update the count label
                    Dim count As Integer = dt.Rows.Count
                    lblCount.Text = If(count = 1, "Showing 1 user", "Showing " & count & " users")

                End Using
            End Using

        Catch ex As Exception
            ShowMessage("Error loading users: " & ex.Message, "error")
        End Try

    End Sub

    ' -------------------------------------------------------
    ' SEARCH HANDLERS
    ' -------------------------------------------------------

    ' Runs when the Search button is clicked
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim searchTerm As String = txtSearch.Text.Trim()
        LoadUsers(searchTerm)
    End Sub

    ' Runs when Clear button is clicked — resets the search
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtSearch.Text = ""        ' Clear the search box
        lblMessage.Visible = False ' Hide any messages
        LoadUsers("")              ' Reload all users
    End Sub

    ' -------------------------------------------------------
    ' EDIT HANDLERS
    ' -------------------------------------------------------

    ' Runs when the user clicks the "Edit" button on a row.
    ' EditIndex tells the GridView which row to put into edit mode.
    ' e.NewEditIndex is the row number that was clicked.
    Protected Sub gvUsers_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvUsers.RowEditing
        gvUsers.EditIndex = e.NewEditIndex  ' Switch that row to edit mode
        LoadUsers(txtSearch.Text.Trim())    ' Rebind data (now with edit controls)
    End Sub

    ' Runs when the user clicks "Cancel" while editing a row.
    ' Setting EditIndex to -1 exits edit mode.
    Protected Sub gvUsers_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvUsers.RowCancelingEdit
        gvUsers.EditIndex = -1 ' -1 means no row is in edit mode
        LoadUsers(txtSearch.Text.Trim())
    End Sub

    ' Runs when the user clicks "Save" after editing.
    ' We read the new values from the edit TextBoxes and UPDATE the database.
    Protected Sub gvUsers_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gvUsers.RowUpdating

        Try
            ' DataKeys holds the primary key (UserID) for each row.
            ' We stored it via DataKeyNames="UserID" in the .aspx.
            ' This lets us get the UserID without showing it in an editable cell.
            Dim userID As Integer = Convert.ToInt32(gvUsers.DataKeys(e.RowIndex).Value)

            ' Get the row that is currently being edited
            Dim row As GridViewRow = gvUsers.Rows(e.RowIndex)

            ' FindControl finds the TextBox inside the EditItemTemplate by its ID.
            ' We cast it to TextBox with DirectCast so we can read .Text.
            Dim txtFullName As TextBox = DirectCast(row.FindControl("txtEditFullName"), TextBox)
            Dim txtEmail As TextBox = DirectCast(row.FindControl("txtEditEmail"), TextBox)

            ' Read the new values the user typed
            Dim newFullName As String = txtFullName.Text.Trim()
            Dim newEmail As String = txtEmail.Text.Trim()

            ' Basic validation — don't save blank values
            If newFullName = "" OrElse newEmail = "" Then
                ShowMessage("Full name and email cannot be empty.", "error")
                Return
            End If

            ' Run the UPDATE query
            Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString
            Dim query As String = "UPDATE Users SET FullName = @FullName, Email = @Email WHERE UserID = @UserID"

            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = newFullName
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = newEmail
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Exit edit mode and reload
            gvUsers.EditIndex = -1
            LoadUsers(txtSearch.Text.Trim())
            ShowMessage("User updated successfully.", "success")

        Catch ex As Exception
            ShowMessage("Error updating user: " & ex.Message, "error")
        End Try

    End Sub

    ' -------------------------------------------------------
    ' DELETE HANDLER
    ' -------------------------------------------------------

    ' Runs when the user clicks the Delete button on a row
    ' (after confirming in the JavaScript popup).
    Protected Sub gvUsers_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvUsers.RowDeleting

        Try
            ' Get the UserID for the row being deleted
            Dim userID As Integer = Convert.ToInt32(gvUsers.DataKeys(e.RowIndex).Value)

            ' Prevent deleting the currently logged-in user
            ' (that would lock them out immediately)
            Dim currentUser As String = CStr(Session("Username"))
            Dim rowUsername As String = CStr(gvUsers.Rows(e.RowIndex).Cells(3).Text)

            If rowUsername.Trim() = currentUser.Trim() Then
                ShowMessage("You cannot delete your own account while logged in.", "error")
                Return
            End If

            ' Run the DELETE query
            Dim connString As String = ConfigurationManager.ConnectionStrings("LoginAppDB").ConnectionString
            Dim query As String = "DELETE FROM Users WHERE UserID = @UserID"

            Using conn As New SqlConnection(connString)
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            ' Reload the grid after deleting
            LoadUsers(txtSearch.Text.Trim())
            ShowMessage("User deleted successfully.", "success")

        Catch ex As Exception
            ShowMessage("Error deleting user: " & ex.Message, "error")
        End Try

    End Sub
    ' -------------------------------------------------------
    ' BACK BUTTON
    ' -------------------------------------------------------
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Dashboard.aspx")
    End Sub

    ' -------------------------------------------------------
    ' SHOWMESSAGE helper
    ' -------------------------------------------------------
    Private Sub ShowMessage(ByVal message As String, ByVal messageType As String)
        lblMessage.Text = message
        lblMessage.Visible = True
        lblMessage.CssClass = If(messageType = "error", "message-label error", "message-label success")
    End Sub

End Class
