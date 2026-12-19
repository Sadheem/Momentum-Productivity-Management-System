<%@ Page Title="Analytics" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" Inherits="Momentum.Web.AnalyticsPage" %>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-heading"><div><div class="eyebrow">NOTICE YOUR PROGRESS</div><h1>Analytics</h1><p>See completed tasks and habit check-ins over time.</p></div></div>
    <section class="card chart-card" aria-labelledby="activityTitle">
        <div class="card-header-row"><div><h2 id="activityTitle" class="card-title"><asp:Label ID="PeriodTitle" runat="server" Text="Weekly activity" /></h2><div class="card-subtitle">Task completions and habit check-ins by day</div></div><div class="analytics-filter"><asp:Label ID="PeriodLabel" runat="server" AssociatedControlID="PeriodInput" CssClass="visually-hidden" Text="Activity period"/><asp:DropDownList ID="PeriodInput" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="PeriodChanged"><asp:ListItem Value="weekly">Last 7 days</asp:ListItem><asp:ListItem Value="monthly">This month</asp:ListItem></asp:DropDownList></div></div>
        <asp:Panel ID="ChartPanel" runat="server"><div class="chart-wrap"><canvas id="activityChart" role="img" aria-label="Chart of tasks completed and habit check-ins for the selected period"><p>Activity chart.</p></canvas></div></asp:Panel>
        <asp:Panel ID="NoActivity" runat="server" CssClass="empty-state analytics-empty" Visible="false"><span class="empty-state-title">No activity for this period yet</span><span>Completions and check-ins will appear here as you record them.</span></asp:Panel>
    </section>
    <div class="section-head"><div><div class="card-title">Daily breakdown</div><div class="card-subtitle">A day-by-day look at your activity</div></div></div>
    <div class="analytics-breakdown"><asp:Repeater ID="Stats" runat="server"><ItemTemplate><article class="card analytics-day-card"><div class="card-subtitle"><%#: Convert.ToDateTime(Eval("DayDate")).ToString("ddd, MMM d") %></div><div class="analytics-day-stat"><strong><%#: Eval("TasksDone") %></strong><span>Tasks</span></div><div class="analytics-day-stat"><strong><%#: Eval("HabitsDone") %></strong><span>Habit check-ins</span></div></article></ItemTemplate></asp:Repeater></div>
    <asp:HiddenField ID="ChartData" runat="server" />
</asp:Content>
<asp:Content ContentPlaceHolderID="TitleContent" runat="server">Analytics</asp:Content>
