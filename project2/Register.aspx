<%@ Page Language="VB" AutoEventWireup="false" CodeFile="Register.aspx.vb" Inherits="Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>

<%-- ==================================================
     REGISTRATION PAGE
     Collects: Full Name, Email, Username, Password.
     ValidationSummary collects all validator errors in one spot.
     ================================================== --%>

<form id="form1" runat="server">

    <div class="page-wrapper">
        <div class="card">

            <h2 class="card-title">&#128100; Create Account</h2>
            <p class="card-subtitle">Fill in the details below to register</p>

            <%-- FULL NAME --%>
            <div class="form-group">
                <asp:Label ID="lblFullName" runat="server" Text="Full Name"
                    AssociatedControlID="txtFullName" CssClass="form-label" />

                <asp:TextBox ID="txtFullName" runat="server"
                    CssClass="form-control"
                    placeholder="e.g. Kofi Mensah" />

                <asp:RequiredFieldValidator ID="rfvFullName" runat="server"
                    ControlToValidate="txtFullName"
                    ErrorMessage="Full name is required."
                    CssClass="error-text" Display="Dynamic" />
            </div>

            <%-- EMAIL ADDRESS --%>
            <div class="form-group">
                <asp:Label ID="lblEmail" runat="server" Text="Email Address"
                    AssociatedControlID="txtEmail" CssClass="form-label" />

                <asp:TextBox ID="txtEmail" runat="server"
                    TextMode="Email"
                    CssClass="form-control"
                    placeholder="e.g. kofi@example.com" />

                <asp:RequiredFieldValidator ID="rfvEmail" runat="server"
                    ControlToValidate="txtEmail"
                    ErrorMessage="Email is required."
                    CssClass="error-text" Display="Dynamic" />

                <%-- RegularExpressionValidator checks format using a pattern.
                     This pattern checks for a valid email format like x@y.z --%>
                <asp:RegularExpressionValidator ID="revEmail" runat="server"
                    ControlToValidate="txtEmail"
                    ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                    ErrorMessage="Please enter a valid email address."
                    CssClass="error-text" Display="Dynamic" />
            </div>

            <%-- USERNAME --%>
            <div class="form-group">
                <asp:Label ID="lblUsername" runat="server" Text="Username"
                    AssociatedControlID="txtUsername" CssClass="form-label" />

                <asp:TextBox ID="txtUsername" runat="server"
                    CssClass="form-control"
                    placeholder="Choose a username" />

                <asp:RequiredFieldValidator ID="rfvUsername" runat="server"
                    ControlToValidate="txtUsername"
                    ErrorMessage="Username is required."
                    CssClass="error-text" Display="Dynamic" />
            </div>

            <%-- PASSWORD --%>
            <div class="form-group">
                <asp:Label ID="lblPassword" runat="server" Text="Password"
                    AssociatedControlID="txtPassword" CssClass="form-label" />

                <asp:TextBox ID="txtPassword" runat="server"
                    TextMode="Password"
                    CssClass="form-control"
                    placeholder="At least 6 characters" />

                <asp:RequiredFieldValidator ID="rfvPassword" runat="server"
                    ControlToValidate="txtPassword"
                    ErrorMessage="Password is required."
                    CssClass="error-text" Display="Dynamic" />

                <%-- MinimumLength validator: password must be at least 6 chars --%>
                <asp:RegularExpressionValidator ID="revPassword" runat="server"
                    ControlToValidate="txtPassword"
                    ValidationExpression=".{6,}"
                    ErrorMessage="Password must be at least 6 characters."
                    CssClass="error-text" Display="Dynamic" />
            </div>

            <%-- CONFIRM PASSWORD --%>
            <div class="form-group">
                <asp:Label ID="lblConfirmPassword" runat="server" Text="Confirm Password"
                    AssociatedControlID="txtConfirmPassword" CssClass="form-label" />

                <asp:TextBox ID="txtConfirmPassword" runat="server"
                    TextMode="Password"
                    CssClass="form-control"
                    placeholder="Repeat your password" />

                <%-- CompareValidator: checks that two fields match.
                     ControlToCompare points to the first password field. --%>
                <asp:CompareValidator ID="cvPassword" runat="server"
                    ControlToValidate="txtConfirmPassword"
                    ControlToCompare="txtPassword"
                    ErrorMessage="Passwords do not match."
                    CssClass="error-text" Display="Dynamic" />
            </div>

            <%-- Message label for success / error feedback --%>
            <asp:Label ID="lblMessage" runat="server"
                CssClass="message-label"
                Visible="False" />

            <asp:Button ID="btnRegister" runat="server"
                Text="Create Account"
                CssClass="btn btn-primary"
                OnClick="btnRegister_Click" />

            <p class="link-text">
                Already have an account?
                <asp:HyperLink ID="lnkLogin" runat="server"
                    NavigateUrl="Login.aspx"
                    Text="Sign in here" />
            </p>

        </div>
    </div>

</form>

</body>
</html>
