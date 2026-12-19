<%@ Page Title="Goals" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.GoalsPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading"><div><div class="eyebrow">LOOK AHEAD</div><h1>Goals &amp; milestones</h1><p>Turn something important into steps you can take.</p></div></div>
    <asp:Label ID="Message" runat="server" />
    <section class="card mb-4" aria-labelledby="newGoalTitle">
        <div class="card-header-row"><div><h2 id="newGoalTitle" class="card-title">Create a goal</h2><div class="card-subtitle">Set a direction, then make progress one milestone at a time.</div></div></div>
        <div class="row g-3">
            <div class="col-lg-4"><asp:Label ID="GoalTitleLabel" runat="server" AssociatedControlID="TitleInput" CssClass="form-label" Text="Goal"/><asp:TextBox ID="TitleInput" runat="server" CssClass="form-control" MaxLength="150" placeholder="What would you like to accomplish?" required="required"/><asp:RequiredFieldValidator ID="GoalTitleRequired" runat="server" ControlToValidate="TitleInput" Display="Dynamic" CssClass="validation-error" ErrorMessage="Enter a goal."/></div>
            <div class="col-lg-3"><asp:Label ID="GoalDescriptionLabel" runat="server" AssociatedControlID="DescriptionInput" CssClass="form-label" Text="Description"/><asp:TextBox ID="DescriptionInput" runat="server" CssClass="form-control" MaxLength="500" placeholder="Why does this matter to you?"/></div>
            <div class="col-sm-6 col-lg-3"><asp:Label ID="TargetLabel" runat="server" AssociatedControlID="TargetInput" CssClass="form-label" Text="Target date"/><asp:TextBox ID="TargetInput" runat="server" CssClass="form-control" TextMode="Date"/></div>
            <div class="col-sm-6 col-lg-2 d-flex align-items-end"><asp:Button runat="server" Text="Add goal" CssClass="btn btn-primary w-100" OnClick="AddGoal_Click"/></div>
        </div>
    </section>
    <div class="row g-4">
        <div class="col-lg-6"><div class="section-head"><div><div class="card-title">Your goals</div><div class="card-subtitle">Progress through completed milestones</div></div></div>
            <div class="card"><asp:Repeater ID="GoalList" runat="server"><ItemTemplate>
                <div class="goal-preview"><div class="goal-preview-head"><strong><%#: Eval("Title") %></strong><span><%#: Eval("Status") %></span></div><div class="task-meta"><%# Eval("TargetDate") == DBNull.Value ? "No target date" : "Target " + Convert.ToDateTime(Eval("TargetDate")).ToString("MMM d, yyyy") %></div><div class="progress mt-2"><div class="progress-bar" style='width:<%# Convert.ToInt32(Eval("Total"))==0?"0":(100*Convert.ToInt32(Eval("Done"))/Convert.ToInt32(Eval("Total"))).ToString() %>%'></div></div><div class="goal-progress-note"><%#: Eval("Done") %> of <%#: Eval("Total") %> milestones complete</div></div>
            </ItemTemplate></asp:Repeater><asp:Panel ID="NoGoals" runat="server" CssClass="empty-state" Visible="false">Set a goal to give your next steps a direction.</asp:Panel></div>
        </div>
        <div class="col-lg-6"><div class="section-head"><div><div class="card-title">Milestones</div><div class="card-subtitle">Add the smaller steps that move a goal forward</div></div></div>
            <div class="card milestone-composer mb-3"><div class="row g-2"><div class="col-md-4"><asp:Label ID="GoalSelectLabel" runat="server" AssociatedControlID="GoalSelect" CssClass="visually-hidden" Text="Goal for milestone"/><asp:DropDownList ID="GoalSelect" runat="server" CssClass="form-select"/></div><div class="col-md-5"><asp:Label ID="MilestoneLabel" runat="server" AssociatedControlID="MilestoneInput" CssClass="visually-hidden" Text="Milestone title"/><asp:TextBox ID="MilestoneInput" runat="server" CssClass="form-control" MaxLength="150" placeholder="Milestone name"/></div><div class="col-md-3"><asp:Button runat="server" Text="Add step" CssClass="btn btn-primary w-100" OnClick="AddMilestone_Click"/></div></div></div>
            <div class="card"><asp:Repeater ID="MilestoneList" runat="server" OnItemCommand="MilestoneCommand"><ItemTemplate><div class="task-row"><asp:LinkButton runat="server" CommandName="complete" CommandArgument='<%# Eval("MilestoneId") %>' CssClass='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "check-dot is-done" : "check-dot" %>' ToolTip="Mark milestone complete" CausesValidation="false"><svg class="icon"><use href='<%# Convert.ToBoolean(Eval("IsCompleted")) ? "#i-checkmark" : "" %>' /></svg></asp:LinkButton><div class="task-copy"><strong><%#: Eval("Title") %></strong><div class="task-meta"><%#: Eval("GoalTitle") %></div></div></div></ItemTemplate></asp:Repeater><asp:Panel ID="NoMilestones" runat="server" CssClass="empty-state" Visible="false">Add a milestone to break your goal into steps.</asp:Panel></div>
        </div>
    </div>
</asp:Content>
