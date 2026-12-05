<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Login.aspx.vb" Inherits="Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>

<%-- ==================================================
     LOGIN PAGE
     This page contains the login form.
     runat="server" means ASP.NET processes this tag.
     ================================================== --%>

<form id="form1" runat="server">

    <div class="page-wrapper">
        <div class="card">

            <%-- App title --%>
            <h2 class="card-title">&#128274; Welcome Back</h2>
            <p class="card-subtitle">Sign in to your account</p>

            <%-- ------------------------------------------------
                 USERNAME FIELD
                 Label: just displays text next to the textbox.
                 AssociatedControlID links it to the TextBox
                 for accessibility (clicking label focuses input).
                 ------------------------------------------------ --%>
            <div class="form-group">
                <asp:Label ID="lblUsername" runat="server"
                    Text="Username"
                    AssociatedControlID="txtUsername"
                    CssClass="form-label" />

                <%-- TextBox: renders as <input type="text">.
                     ID is how we reference it in VB code. --%>
                <asp:TextBox ID="txtUsername" runat="server"
                    CssClass="form-control"
                    placeholder="Enter your username" />

                <%-- RequiredFieldValidator: runs client-side AND
                     server-side validation automatically.
                     ControlToValidate points to the TextBox ID. --%>
                <asp:RequiredFieldValidator
                    ID="rfvUsername" runat="server"
                    ControlToValidate="txtUsername"
                    ErrorMessage="Username is required."
                    CssClass="error-text"
                    Display="Dynamic" />
            </div>

            <%-- ------------------------------------------------
                 PASSWORD FIELD
                 TextMode="Password" renders as <input type="password">
                 so characters are hidden with dots.
                 ------------------------------------------------ --%>
            <div class="form-group">
                <asp:Label ID="lblPassword" runat="server"
                    Text="Password"
                    AssociatedControlID="txtPassword"
                    CssClass="form-label" />

                <asp:TextBox ID="txtPassword" runat="server"
                    TextMode="Password"
                    CssClass="form-control"
                    placeholder="Enter your password" />

                <asp:RequiredFieldValidator
                    ID="rfvPassword" runat="server"
                    ControlToValidate="txtPassword"
                    ErrorMessage="Password is required."
                    CssClass="error-text"
                    Display="Dynamic" />
            </div>

            <%-- Label used to show error/success messages from code-behind.
                 Visible="False" means it is hidden until code shows it. --%>
            <asp:Label ID="lblMessage" runat="server"
                CssClass="message-label"
                Visible="False" />

            <%-- Button: triggers a postback (HTTP POST) to the server.
                 OnClick links to the Sub in the .vb code-behind file. --%>
            <asp:Button ID="btnLogin" runat="server"
                Text="Sign In"
                CssClass="btn btn-primary"
                OnClick="btnLogin_Click" />

            <p class="link-text">
                Don&apos;t have an account?
                <%-- HyperLink renders as a plain <a> tag. --%>
                <asp:HyperLink ID="lnkRegister" runat="server"
                    NavigateUrl="Register.aspx"
                    Text="Register here" />
            </p>

        </div>
    </div>

</form>

</body>
</html>
