<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Dashboard.aspx.vb" Inherits="Dashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Dashboard</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>

<%-- ==================================================
     DASHBOARD PAGE
     Only accessible after successful login.
     The code-behind redirects to Login.aspx if the user
     is not logged in (no Session variable set).
     ================================================== --%>

<form id="form1" runat="server">

    <div class="page-wrapper">
        <div class="card wide-card">

            <h2 class="card-title">&#127968; Dashboard</h2>

            <%-- This label is filled in by code-behind with the
                 logged-in user's name from Session. --%>
            <asp:Label ID="lblWelcome" runat="server"
                CssClass="welcome-text" />

            <p class="card-subtitle">You have successfully logged in.</p>

            <div class="info-box">
                <p>&#9989; Your account is active and ready to use.</p>
            </div>

            <%-- View Users button — takes the admin to the user list
                 where Search, Edit and Delete all happen. --%>
            <asp:Button ID="btnViewUsers" runat="server"
                Text="&#128101; View All Users"
                CssClass="btn btn-primary"
                OnClick="btnViewUsers_Click" />

            <%-- Logout button clears the session and returns to login --%>
            <asp:Button ID="btnLogout" runat="server"
                Text="&#128274; Logout"
                CssClass="btn btn-secondary"
                OnClick="btnLogout_Click" />

        </div>
    </div>

</form>

</body>
</html>

