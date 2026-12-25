<%@ Page Title="Members" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Members.aspx.cs" Inherits="RiversideGym.Legacy.MembersPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Members</h1>
    <asp:Panel ID="SearchPanel" runat="server" DefaultButton="SearchButton">
        <asp:TextBox ID="SearchBox" runat="server" placeholder="Name or email" />
        <asp:Button ID="SearchButton" runat="server" Text="Search" OnClick="SearchButton_Click" CausesValidation="false" />
        <a href="MemberEdit.aspx" class="button">Add member</a>
    </asp:Panel>
    <asp:GridView ID="MembersGrid" runat="server" AutoGenerateColumns="false" CssClass="grid" EmptyDataText="No members found.">
        <Columns>
            <asp:TemplateField HeaderText="Name">
                <ItemTemplate>
                    <a href="MemberEdit.aspx?id=<%# Eval("MemberId") %>"><%#: Eval("LastName") %>, <%#: Eval("FirstName") %></a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="MembershipType" HeaderText="Membership" />
            <asp:BoundField DataField="JoinedOn" HeaderText="Joined" DataFormatString="{0:dd/MM/yyyy}" />
            <asp:CheckBoxField DataField="IsActive" HeaderText="Active" />
        </Columns>
    </asp:GridView>
</asp:Content>
