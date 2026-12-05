' ===========================================================
' DASHBOARD.ASPX.VB — Code-Behind for Dashboard Page
' ===========================================================
' This page is the "protected" page — only logged-in users
' should see it. The Page_Load checks for a valid session.
' ===========================================================

Partial Class Dashboard
    Inherits System.Web.UI.Page


    ' -------------------------------------------------------
    ' PAGE_LOAD — runs every time the dashboard is requested
    ' -------------------------------------------------------
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        ' SESSION CHECK — the most important line in this file.
        '
        ' Session("Username") was set in Login.aspx.vb when login succeeded.
        ' If it is Nothing (empty), the user never logged in,
        ' so we redirect them back to the login page immediately.
        '
        ' This prevents direct URL access (e.g. typing /Dashboard.aspx
        ' in the browser without logging in first).
        If Session("Username") Is Nothing Then
            Response.Redirect("Login.aspx")
        End If

        ' Only set up the welcome message on the first load,
        ' not on every postback (e.g., when Logout is clicked).
        If Not IsPostBack Then
            ' Read the username stored in Session and display it.
            ' CStr() converts the Session object to a String.
            lblWelcome.Text = "Welcome, " & CStr(Session("Username")) & "!"
        End If

    End Sub


    ' -------------------------------------------------------
    ' BTNVIEWUSERS_CLICK — navigates to the View Users page
    ' -------------------------------------------------------
    Protected Sub btnViewUsers_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnViewUsers.Click
        Response.Redirect("ViewUsers.aspx")
    End Sub


    ' -------------------------------------------------------
    ' BTNLOGOUT_CLICK — clears session and redirects to login
    ' -------------------------------------------------------
    Protected Sub btnLogout_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLogout.Click

        ' Session.Clear() removes ALL session variables (logs out the user).
        Session.Clear()

        ' Session.Abandon() also destroys the session object on the server.
        Session.Abandon()

        ' Send user back to the login page
        Response.Redirect("Login.aspx")

    End Sub

End Class