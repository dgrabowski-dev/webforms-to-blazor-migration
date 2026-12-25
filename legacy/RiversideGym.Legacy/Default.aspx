<%@ Page Title="Home" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="RiversideGym.Legacy.DefaultPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Welcome</h1>
    <p>Active members: <strong><asp:Literal ID="ActiveMembers" runat="server" /></strong></p>
    <p>Upcoming classes: <strong><asp:Literal ID="UpcomingClasses" runat="server" /></strong></p>
</asp:Content>
