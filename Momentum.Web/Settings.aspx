<%@ Page Title="Settings" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.SettingsPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading"><div><div class="eyebrow">YOUR PREFERENCES</div><h1>Settings</h1><p>Make Momentum feel right for the way you work.</p></div></div>
    <asp:Label ID="Message" runat="server" />
    <div class="settings-sections">
        <section class="card settings-section" aria-labelledby="appearanceTitle">
            <div class="card-header-row"><div><h2 id="appearanceTitle" class="card-title">Appearance</h2><div class="card-subtitle">Choose a theme for this workspace.</div></div></div>
            <div class="settings-row"><div class="settings-copy"><asp:Label ID="ThemeLabel" runat="server" AssociatedControlID="ThemeInput" CssClass="settings-label" Text="Color theme"/><span>Choose a light or dark appearance for this workspace.</span></div><div class="settings-control"><asp:DropDownList ID="ThemeInput" runat="server" CssClass="form-select"><asp:ListItem Value="Dark">Dark</asp:ListItem><asp:ListItem Value="Light">Light</asp:ListItem></asp:DropDownList></div></div>
        </section>
        <section class="card settings-section" aria-labelledby="notificationTitle">
            <div class="card-header-row"><div><h2 id="notificationTitle" class="card-title">Notifications</h2><div class="card-subtitle">Manage which notification channels are enabled.</div></div></div>
            <div class="settings-row"><div class="settings-copy"><strong>Email notifications</strong><span>Receive notifications by email when available.</span></div><div class="settings-control"><div class="form-check form-switch"><input id="EmailInput" runat="server" type="checkbox" class="form-check-input" /><label class="form-check-label" for="<%= EmailInput.ClientID %>">Enabled</label></div></div></div>
            <div class="settings-row"><div class="settings-copy"><strong>Browser notifications</strong><span>Keep your browser notification preference on file.</span></div><div class="settings-control"><div class="form-check form-switch"><input id="BrowserInput" runat="server" type="checkbox" class="form-check-input" /><label class="form-check-label" for="<%= BrowserInput.ClientID %>">Enabled</label></div></div></div>
            <div class="settings-row"><div class="settings-copy"><strong>Reminder notifications</strong><span>Allow reminder notifications when they are available.</span></div><div class="settings-control"><div class="form-check form-switch"><input id="RemindersInput" runat="server" type="checkbox" class="form-check-input" /><label class="form-check-label" for="<%= RemindersInput.ClientID %>">Enabled</label></div></div></div>
            <div class="settings-actions"><asp:Button runat="server" Text="Save preferences" CssClass="btn btn-primary" OnClick="Save_Click" /></div>
        </section>
    </div>
</asp:Content>
