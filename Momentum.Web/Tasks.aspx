<%@ Page Title="All tasks" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.TasksPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading"><div><div class="eyebrow">PLAN WITH CLARITY</div><h1>All tasks</h1><p>Keep your commitments clear, organized and moving forward.</p></div></div>
    <asp:Label ID="Message" runat="server" />
    <section class="card task-composer mb-4" aria-labelledby="createTaskTitle">
        <div class="card-header-row"><div><h2 id="createTaskTitle" class="card-title">Add a task</h2><div class="card-subtitle">Capture the next thing you want to get done.</div></div></div>
        <div class="row g-3">
            <div class="col-lg-5"><asp:Label ID="TaskTitleLabel" runat="server" AssociatedControlID="TitleInput" CssClass="form-label" Text="Task name"/><asp:TextBox ID="TitleInput" runat="server" CssClass="form-control" MaxLength="150" placeholder="What needs doing?" required="required"/><asp:RequiredFieldValidator ID="TitleRequired" runat="server" ControlToValidate="TitleInput" Display="Dynamic" CssClass="validation-error" ValidationGroup="TaskEntry" ErrorMessage="Enter a task name."/></div>
            <div class="col-sm-6 col-lg-3"><asp:Label ID="DueLabel" runat="server" AssociatedControlID="DueInput" CssClass="form-label" Text="Due date and time"/><asp:TextBox ID="DueInput" runat="server" CssClass="form-control" TextMode="DateTimeLocal"/></div>
            <div class="col-sm-6 col-lg-2"><asp:Label ID="PriorityLabel" runat="server" AssociatedControlID="PriorityInput" CssClass="form-label" Text="Priority"/><asp:DropDownList ID="PriorityInput" runat="server" CssClass="form-select"><asp:ListItem Value="medium">Medium</asp:ListItem><asp:ListItem Value="high">High</asp:ListItem><asp:ListItem Value="low">Low</asp:ListItem></asp:DropDownList></div>
            <div class="col-lg-2 d-flex align-items-end"><asp:Button ID="AddButton" runat="server" Text="Add task" CssClass="btn btn-primary w-100" ValidationGroup="TaskEntry" OnClick="AddTask_Click"/></div>
            <div class="col-12"><asp:Label ID="DescriptionLabel" runat="server" AssociatedControlID="DescriptionInput" CssClass="form-label" Text="Notes (optional)"/><asp:TextBox ID="DescriptionInput" runat="server" CssClass="form-control" MaxLength="2000" placeholder="Add context or details"/></div>
        </div>
    </section>
    <div class="section-head task-list-heading"><div><div class="card-title">Your tasks</div><div class="card-subtitle">Private to your account</div></div><span class="list-hint">Select the circle to complete a task</span></div>
    <div class="card task-list-card"><asp:Repeater ID="TaskList" runat="server" OnItemCommand="TaskCommand"><ItemTemplate>
        <div class="task-row">
            <asp:LinkButton runat="server" CommandName='<%# Convert.ToString(Eval("Tasks_Status")) == "completed" ? "reopen" : "done" %>' CommandArgument='<%# Eval("TaskId") %>' CssClass="check-dot" ToolTip='<%# Convert.ToString(Eval("Tasks_Status")) == "completed" ? "Reopen task" : "Mark task complete" %>' aria-label='<%# Convert.ToString(Eval("Tasks_Status")) == "completed" ? "Reopen task" : "Mark task complete" %>' CausesValidation="false"><svg class="icon"><use href="#i-checkmark" /></svg></asp:LinkButton>
            <div class="task-copy"><strong><%#: Eval("Title") %></strong><div class="task-meta"><%#: Eval("Tasks_Status") %><%# Eval("DueDate") == DBNull.Value ? "" : " \u00b7 Due " + Convert.ToDateTime(Eval("DueDate")).ToString("MMM d, yyyy h:mm tt") %></div><div class="task-meta"><%#: Eval("Tasks_Description") %></div></div>
            <span class='badge-priority <%#: Eval("Tasks_Priority") %>'><%#: Eval("Tasks_Priority") %></span>
            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("TaskId") %>' CssClass="btn btn-sm btn-outline-secondary task-delete" OnClientClick="return confirm('Remove this task from your list?')" aria-label="Cancel task" CausesValidation="false">Cancel</asp:LinkButton>
        </div>
    </ItemTemplate></asp:Repeater><asp:Panel ID="NoTasks" runat="server" CssClass="empty-state" Visible="false">No tasks yet. Add your first task above.</asp:Panel></div>
</asp:Content>
