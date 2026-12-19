<%@ Page Title="Journal" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.JournalPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading"><div><div class="eyebrow">PAUSE &amp; REFLECT</div><h1>Daily journal</h1><p>Capture what mattered today. Your entry stays private to you.</p></div></div>
    <asp:Label ID="Message" runat="server" />
    <div class="row g-4">
        <div class="col-lg-7"><section class="card journal-compose" aria-labelledby="journalTitle"><div class="journal-date"><svg class="icon"><use href="#i-journal" /></svg><%= DateTime.Today.ToString("dddd, MMMM d, yyyy") %></div><h2 id="journalTitle" class="card-title journal-title">How was today?</h2><p class="journal-prompt">Give yourself a moment to notice the good, the hard, and what you want next.</p>
            <div class="mb-3"><asp:Label ID="MoodLabel" runat="server" AssociatedControlID="MoodInput" CssClass="form-label" Text="Mood (optional)"/><asp:DropDownList ID="MoodInput" runat="server" CssClass="form-select"><asp:ListItem Value="">Choose a mood</asp:ListItem><asp:ListItem>Great</asp:ListItem><asp:ListItem>Good</asp:ListItem><asp:ListItem>Okay</asp:ListItem><asp:ListItem>Low</asp:ListItem><asp:ListItem>Challenging</asp:ListItem></asp:DropDownList></div>
            <div class="mb-3"><asp:Label ID="ReflectionLabel" runat="server" AssociatedControlID="ReflectionInput" CssClass="form-label" Text="Your reflection"/><asp:TextBox ID="ReflectionInput" runat="server" CssClass="form-control journal-textarea" TextMode="MultiLine" Rows="10" MaxLength="20000" placeholder="What went well? What was challenging? What would you like to focus on tomorrow?"/></div>
            <div class="journal-actions"><span class="list-hint">Only you can see your reflections.</span><asp:Button runat="server" Text="Save reflection" CssClass="btn btn-primary" OnClick="Save_Click"/></div>
        </section></div>
        <div class="col-lg-5"><div class="section-head journal-history-heading"><div><div class="card-title">Recent entries</div><div class="card-subtitle">Look back at the days behind you</div></div></div><div class="card journal-history"><asp:Repeater ID="History" runat="server"><ItemTemplate><article class="journal-entry"><div class="journal-entry-date"><strong><%#: Convert.ToDateTime(Eval("ReflectionDate")).ToString("MMM d, yyyy") %></strong><span><%#: Eval("Mood") %></span></div><p><%#: Eval("ReflectionText") %></p></article></ItemTemplate></asp:Repeater></div></div>
    </div>
</asp:Content>
