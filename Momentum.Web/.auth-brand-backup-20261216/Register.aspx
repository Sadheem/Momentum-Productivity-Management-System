<%@ Page Title="Create account" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.RegisterPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <section class="auth-wrap" aria-labelledby="registerTitle">
        <div class="auth-card card">
            <a class="brand" href="Dashboard.aspx" aria-label="Momentum home"><span>momentum</span></a>
            <div class="eyebrow">A FRESH START</div>
            <h1 id="registerTitle">Create your account</h1>
            <p class="text-secondary">Make space for the things you want to move forward.</p>
            <asp:Label ID="Message" runat="server" CssClass="auth-feedback" />
            <div class="mb-3">
                <asp:Label ID="NameLabel" runat="server" AssociatedControlID="NameInput" CssClass="form-label" Text="Full name" />
                <asp:TextBox ID="NameInput" runat="server" CssClass="form-control" MaxLength="100" autocomplete="name" placeholder="Your name" required="required" />
                <asp:RequiredFieldValidator ID="NameRequired" runat="server" ControlToValidate="NameInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Enter your name." />
            </div>
            <div class="mb-3">
                <asp:Label ID="EmailLabel" runat="server" AssociatedControlID="EmailInput" CssClass="form-label" Text="Email address" />
                <asp:TextBox ID="EmailInput" runat="server" TextMode="Email" CssClass="form-control" MaxLength="150" autocomplete="email" placeholder="you@example.com" required="required" />
                <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="EmailInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Enter your email address." />
            </div>
            <div class="mb-3">
                <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="PasswordInput" CssClass="form-label" Text="Password" />
                <div class="input-group">
                    <asp:TextBox ID="PasswordInput" runat="server" TextMode="Password" CssClass="form-control" autocomplete="new-password" placeholder="At least 10 characters" required="required" />
                    <button class="btn password-toggle" type="button" data-password-toggle="<%= PasswordInput.ClientID %>" aria-label="Show password">Show</button>
                </div>
                <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="PasswordInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Choose a password." />
            </div>
            <div class="mb-4">
                <asp:Label ID="ConfirmLabel" runat="server" AssociatedControlID="ConfirmInput" CssClass="form-label" Text="Confirm password" />
                <div class="input-group">
                    <asp:TextBox ID="ConfirmInput" runat="server" TextMode="Password" CssClass="form-control" autocomplete="new-password" placeholder="Enter it again" required="required" />
                    <button class="btn password-toggle" type="button" data-password-toggle="<%= ConfirmInput.ClientID %>" aria-label="Show password">Show</button>
                </div>
                <asp:RequiredFieldValidator ID="ConfirmRequired" runat="server" ControlToValidate="ConfirmInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Confirm your password." />
            </div>
            <asp:Button runat="server" Text="Create account" CssClass="btn btn-primary" OnClick="Register_Click" />
            <div class="auth-footer">Already have an account? <a href="Login.aspx">Sign in</a></div>
        </div>
        <p class="auth-privacy">Your personal records stay private to your account.</p>
    </section>
</asp:Content>
