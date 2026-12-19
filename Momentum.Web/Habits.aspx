<%@ Page Title="Habits" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.HabitsPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading"><div><div class="eyebrow">BUILD CONSISTENCY</div><h1>Habits</h1><p>Small routines become meaningful when you return to them.</p></div></div>
    <asp:Label ID="Message" runat="server" />
    <section class="card habit-composer mb-4" aria-labelledby="createHabitTitle">
        <div class="card-header-row"><div><h2 id="createHabitTitle" class="card-title">Create a habit</h2><div class="card-subtitle">Choose a routine you would like to practice.</div></div></div>
        <div class="row g-3">
            <div class="col-lg-5"><asp:Label ID="HabitNameLabel" runat="server" AssociatedControlID="NameInput" CssClass="form-label" Text="Habit name"/><asp:TextBox ID="NameInput" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. Read for 20 minutes" required="required"/><asp:RequiredFieldValidator ID="NameRequired" runat="server" ControlToValidate="NameInput" Display="Dynamic" CssClass="validation-error" ValidationGroup="HabitEntry" ErrorMessage="Enter a habit name."/></div>
            <div class="col-sm-6 col-lg-3"><asp:Label ID="FrequencyLabel" runat="server" AssociatedControlID="FrequencyInput" CssClass="form-label" Text="Schedule"/><asp:DropDownList ID="FrequencyInput" runat="server" CssClass="form-select"><asp:ListItem Value="daily">Daily</asp:ListItem><asp:ListItem Value="weekly">Weekly</asp:ListItem></asp:DropDownList></div>
            <div class="col-sm-6 col-lg-2"><asp:Label ID="TargetLabel" runat="server" AssociatedControlID="TargetInput" CssClass="form-label" Text="Weekly target"/><asp:DropDownList ID="TargetInput" runat="server" CssClass="form-select"><asp:ListItem>1</asp:ListItem><asp:ListItem>2</asp:ListItem><asp:ListItem>3</asp:ListItem><asp:ListItem Selected="True">4</asp:ListItem><asp:ListItem>5</asp:ListItem><asp:ListItem>6</asp:ListItem><asp:ListItem>7</asp:ListItem></asp:DropDownList></div>
            <div class="col-lg-2 d-flex align-items-end"><asp:Button runat="server" Text="Add habit" CssClass="btn btn-primary w-100" ValidationGroup="HabitEntry" OnClick="AddHabit_Click"/></div>
            <div class="col-12"><asp:Label ID="HabitDescriptionLabel" runat="server" AssociatedControlID="DescriptionInput" CssClass="form-label" Text="Description (optional)"/><asp:TextBox ID="DescriptionInput" runat="server" CssClass="form-control" placeholder="What makes this routine meaningful to you?"/></div>
        </div>
    </section>
    <div class="section-head"><div><div class="card-title">Today's check-in</div><div class="card-subtitle">Your habits are tracked separately from tasks.</div></div><span class="list-hint">One completion per habit each day</span></div>
    <div class="card habit-list-card"><asp:Repeater ID="HabitList" runat="server" OnItemCommand="HabitCommand"><ItemTemplate>
        <div class="habit-row">
            <asp:LinkButton runat="server" CommandName="complete" CommandArgument='<%# Eval("HabitId") %>' CssClass='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "check-dot is-done" : "check-dot" %>' ToolTip="Complete today's habit" CausesValidation="false"><svg class="icon"><use href='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "#i-checkmark" : "" %>' /></svg></asp:LinkButton>
            <div class="task-copy"><strong><%#: Eval("HabitName") %></strong><div class="task-meta"><%#: Eval("FrequencyType") %> routine &middot; target <%#: Eval("TargetCount") %> / week</div><div class="task-meta"><%#: Eval("HabitDescription") %></div></div>
            <span class='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "habit-done" : "habit-pending" %>'><%# Convert.ToBoolean(Eval("IsCompleted")) ? "Done today" : "Check in" %></span>
        </div>
    </ItemTemplate></asp:Repeater><asp:Panel ID="NoHabits" runat="server" CssClass="empty-state" Visible="false">No habits yet. Choose one small practice to begin.</asp:Panel></div>
</asp:Content>
