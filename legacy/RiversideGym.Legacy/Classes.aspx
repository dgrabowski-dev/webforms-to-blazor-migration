<%@ Page Title="Classes" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Classes.aspx.cs" Inherits="RiversideGym.Legacy.ClassesPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <h1>Upcoming classes</h1>
    <asp:GridView ID="ClassesGrid" runat="server" AutoGenerateColumns="false" CssClass="grid" EmptyDataText="No upcoming classes.">
        <Columns>
            <asp:BoundField DataField="Name" HeaderText="Class" />
            <asp:BoundField DataField="Instructor" HeaderText="Instructor" />
            <asp:BoundField DataField="StartsAt" HeaderText="Starts" DataFormatString="{0:ddd dd/MM HH:mm}" />
            <asp:BoundField DataField="DurationMinutes" HeaderText="Minutes" />
            <asp:TemplateField HeaderText="Booked">
                <ItemTemplate><%# Eval("BookedCount") %> / <%# Eval("Capacity") %></ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>

    <h2>Book a member on a class</h2>
    <div class="form-row">
        <label for="<%= MemberList.ClientID %>">Member</label>
        <asp:DropDownList ID="MemberList" runat="server" DataTextField="DisplayName" DataValueField="MemberId" />
    </div>
    <div class="form-row">
        <label for="<%= ClassList.ClientID %>">Class</label>
        <asp:DropDownList ID="ClassList" runat="server" DataTextField="Name" DataValueField="ClassId" />
    </div>
    <asp:Button ID="BookButton" runat="server" Text="Book" OnClick="BookButton_Click" />
    <p><asp:Label ID="Message" runat="server" EnableViewState="false" /></p>
</asp:Content>
