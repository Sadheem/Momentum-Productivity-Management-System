<%@ Page Title="Sign in" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.LoginPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="auth-wrap" aria-labelledby="loginTitle">
        <div class="auth-card card">
            <a class="brand" href="Dashboard.aspx" aria-label="Momentum home"><span>momentum</span></a>
            <div class="eyebrow">WELCOME BACK</div>
            <h1 id="loginTitle">Sign in to your space</h1>
            <p class="text-secondary">A clear next step is waiting for you.</p>
            <asp:Label ID="Message" runat="server" CssClass="auth-feedback" />
            <div class="mb-3">
                <asp:Label ID="EmailLabel" runat="server" AssociatedControlID="EmailInput" CssClass="form-label" Text="Email address" />
                <asp:TextBox ID="EmailInput" runat="server" TextMode="Email" CssClass="form-control" MaxLength="150" autocomplete="username" placeholder="you@example.com" required="required" />
                <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="EmailInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Enter your email address." />
            </div>
            <div class="mb-4">
                <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="PasswordInput" CssClass="form-label" Text="Password" />
                <div class="input-group">
                    <asp:TextBox ID="PasswordInput" runat="server" TextMode="Password" CssClass="form-control" autocomplete="current-password" placeholder="Your password" required="required" />
                    <button class="btn password-toggle" type="button" data-password-toggle="<%= PasswordInput.ClientID %>" aria-label="Show password">Show</button>
                </div>
                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="PasswordInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Enter your password." />
            </div>
            <asp:Button runat="server" Text="Sign in" CssClass="btn btn-primary" OnClick="SignIn_Click" />
            <div class="auth-footer">New to Momentum? <a href="Register.aspx">Create an account</a></div>
        </div>
        <p class="auth-privacy">A personal space for your plans, routines and progress.</p>
    </section>
</asp:Content>
