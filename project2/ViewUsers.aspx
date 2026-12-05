<%@ Page Language="VB" AutoEventWireup="false" CodeFile="ViewUsers.aspx.vb" Inherits="ViewUsers" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registered Users</title>
    <link href="Styles/Site.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
      <div class="page-wrapper">
        <div class="card wide-card">

          <h2 class="card-title">&#128101; Registered Users</h2>
          <p class="card-subtitle">Manage all accounts in the database</p>

          <%-- ==================================================
               SEARCH BAR
               TextBox + Button side by side.
               User types a name/email/username to filter.
               ================================================== --%>
          <div class="search-bar">
            <asp:TextBox ID="txtSearch" runat="server"
                  CssClass="form-control search-input"
                  placeholder="Search by name, email or username..." />
            <asp:Button ID="btnSearch" runat="server"
                  Text="&#128269; Search"
                  CssClass="btn btn-primary search-btn"
                  OnClick="btnSearch_Click" />
            <asp:Button ID="btnClear" runat="server"
                  Text="Clear"
                  CssClass="btn btn-secondary search-btn"
                  OnClick="btnClear_Click" />
          </div>

          <%-- Feedback message (success/error) --%>
          <asp:Label ID="lblMessage" runat="server"
                CssClass="message-label"
                Visible="False" />

          <%-- Count label --%>
          <asp:Label ID="lblCount" runat="server" CssClass="count-label" />

          <%-- ==================================================
               GRIDVIEW — main data table
               DataKeyNames="UserID" stores the UserID for
               each row so we can use it in Edit/Delete events
               without showing it in a column.

               OnRowEditing   — fires when Edit is clicked
               OnRowUpdating  — fires when Update is clicked
               OnRowCancelEdit — fires when Cancel is clicked
               OnRowDeleting  — fires when Delete is clicked
               ================================================== --%>
          <asp:GridView ID="gvUsers" runat="server"
                AutoGenerateColumns="False"
                CssClass="users-table"
                EmptyDataText="No users found."
                GridLines="None"
                DataKeyNames="UserID"
                OnRowEditing="gvUsers_RowEditing"
                OnRowUpdating="gvUsers_RowUpdating"
                OnRowCancelingEdit="gvUsers_RowCancelingEdit"
                OnRowDeleting="gvUsers_RowDeleting">

            <Columns>

              <%-- ID column (read-only) --%>
              <asp:BoundField DataField="UserID"
                    HeaderText="#"
                    ReadOnly="True"
                    ItemStyle-CssClass="col-id" />

              <%-- TemplateField gives full control over
                   what shows in view mode vs edit mode.
                   ItemTemplate = normal display
                   EditItemTemplate = shown when row is in edit mode --%>
              <asp:TemplateField HeaderText="Full Name">
                <ItemTemplate>
                  <%-- Eval("FullName") reads the value from the data source --%>
                  <asp:Label runat="server" Text='<%# Eval("FullName") %>'
                        CssClass="col-name" />
                </ItemTemplate>
                <EditItemTemplate>
                  <%-- Bind("FullName") is two-way: reads AND writes back --%>
                  <asp:TextBox ID="txtEditFullName" runat="server"
                        Text='<%# Bind("FullName") %>'
                        CssClass="edit-input" />
                </EditItemTemplate>
              </asp:TemplateField>

              <asp:TemplateField HeaderText="Email">
                <ItemTemplate>
                  <asp:Label runat="server" Text='<%# Eval("Email") %>'
                        CssClass="col-email" />
                </ItemTemplate>
                <EditItemTemplate>
                  <asp:TextBox ID="txtEditEmail" runat="server"
                        Text='<%# Bind("Email") %>'
                        CssClass="edit-input" />
                </EditItemTemplate>
              </asp:TemplateField>

              <asp:TemplateField HeaderText="Username">
                <ItemTemplate>
                  <asp:Label runat="server" Text='<%# Eval("Username") %>'
                        CssClass="col-username" />
                </ItemTemplate>
                <EditItemTemplate>
                  <%-- Username is read-only in edit mode --%>
                  <asp:Label runat="server" Text='<%# Eval("Username") %>'
                        CssClass="col-username" />
                </EditItemTemplate>
              </asp:TemplateField>

              <asp:BoundField DataField="CreatedDate"
                    HeaderText="Registered On"
                    DataFormatString="{0:dd MMM yyyy}"
                    HtmlEncode="False"
                    ReadOnly="True"
                    ItemStyle-CssClass="col-date" />

              <%-- CommandField generates Edit/Update/Cancel/Delete
                   buttons automatically for each row. --%>
              <asp:CommandField HeaderText="Actions"
                    ShowEditButton="True"
                    ShowDeleteButton="True"
                    EditText="&#9998; Edit"
                    UpdateText="&#10003; Save"
                    CancelText="&#10005; Cancel"
                    DeleteText="&#128465; Delete"
                    ButtonType="Button"
                    ItemStyle-CssClass="col-actions"
                    ControlStyle-CssClass="btn-action" />
            </Columns>

            <HeaderStyle CssClass="grid-header" />
            <AlternatingRowStyle CssClass="grid-alt-row" />
            <RowStyle CssClass="grid-row" />
            <EditRowStyle CssClass="grid-edit-row" />

          </asp:GridView>

          <asp:Button ID="btnBack" runat="server"
                Text="&#8592; Back to Dashboard"
                CssClass="btn btn-secondary"
                OnClick="btnBack_Click" />

        </div>
      </div>

      <%-- ==================================================
           DELETE CONFIRMATION — JavaScript popup
           Before deleting, ask the user to confirm.
           This runs on the client (browser) before any
           postback happens.
           ================================================== --%>
      <script type="text/javascript">
        // Find every Delete button in the grid and attach a confirm dialog
        window.onload = function () {
          var grid = document.querySelector('.users-table');
          if (!grid) return;
          var buttons = grid.querySelectorAll('input[value*="Delete"], button');
          buttons.forEach(function (btn) {
            if (btn.value && btn.value.indexOf('Delete') >= 0 ||
                btn.innerHTML && btn.innerHTML.indexOf('Delete') >= 0) {
              btn.onclick = function () {
                return confirm('Are you sure you want to delete this user? This cannot be undone.');
              };
            }
          });
        };
      </script>

    </form>
</body>
</html>
