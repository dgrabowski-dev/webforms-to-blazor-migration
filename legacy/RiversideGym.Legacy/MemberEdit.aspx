<%@ Page Title="Edit member" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MemberEdit.aspx.cs" Inherits="RiversideGym.Legacy.MemberEditPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1><asp:Literal ID="Heading" runat="server" Text="Add member" /></h1>
    <div class="form-row">
        <label for="<%= FirstName.ClientID %>">First name</label>
        <asp:TextBox ID="FirstName" runat="server" MaxLength="50" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="FirstName" ErrorMessage="Required" CssClass="error" Display="Dynamic" />
    </div>
    <div class="form-row">
        <label for="<%= LastName.ClientID %>">Last name</label>
        <asp:TextBox ID="LastName" runat="server" MaxLength="50" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="LastName" ErrorMessage="Required" CssClass="error" Display="Dynamic" />
    </div>
    <div class="form-row">
        <label for="<%= Email.ClientID %>">Email</label>
        <asp:TextBox ID="Email" runat="server" MaxLength="256" />
        <asp:RequiredFieldValidator runat="server" ControlToValidate="Email" ErrorMessage="Required" CssClass="error" Display="Dynamic" />
        <asp:RegularExpressionValidator runat="server" ControlToValidate="Email" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Not a valid email" CssClass="error" Display="Dynamic" />
    </div>
    <div class="form-row">
        <label for="<%= Phone.ClientID %>">Phone</label>
        <asp:TextBox ID="Phone" runat="server" MaxLength="30" />
    </div>
    <div class="form-row">
        <label for="<%= MembershipType.ClientID %>">Membership</label>
        <asp:DropDownList ID="MembershipType" runat="server">
            <asp:ListItem>Standard</asp:ListItem>
            <asp:ListItem>Premium</asp:ListItem>
            <asp:ListItem>Student</asp:ListItem>
        </asp:DropDownList>
    </div>
    <div class="form-row">
        <label for="<%= IsActive.ClientID %>">Active</label>
        <asp:CheckBox ID="IsActive" runat="server" Checked="true" />
    </div>
    <asp:Button ID="SaveButton" runat="server" Text="Save" OnClick="SaveButton_Click" />
    <a href="Members.aspx">Cancel</a>
</asp:Content>
