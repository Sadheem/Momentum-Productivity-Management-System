using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Momentum.BLL;

namespace Momentum.Web
{
    public class DashboardPage : MomentumPage
    {
        private readonly Services svc = new Services();
        protected Label GreetingName, OpenTasks, HabitsDone, TasksDone, XpTotal, TaskProgressText;
        protected Repeater TaskList, OverdueList, UnscheduledList, HabitList, GoalList, UpcomingList, RecentList;
        protected Panel NoTasks, NoOverdue, NoUnscheduled, NoHabits, NoGoals, NoUpcoming, NoRecent;
        protected Label HabitFeedback;
        protected System.Web.UI.HtmlControls.HtmlGenericControl TaskProgressBar;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx", true); return; }
            if (IsPostBack) return;

            string habitFeedback = Convert.ToString(Session["DashboardHabitFeedback"]);
            if (!string.IsNullOrEmpty(habitFeedback))
            {
                HabitFeedback.Text = Server.HtmlEncode(habitFeedback);
                HabitFeedback.Visible = true;
                Session.Remove("DashboardHabitFeedback");
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            string fullName = Convert.ToString(Session["FullName"]);
            int firstSpace = fullName.IndexOf(' ');
            GreetingName.Text = Server.HtmlEncode(firstSpace > 0 ? fullName.Substring(0, firstSpace) : fullName);

            DataTable tasks = svc.Tasks(userId);
            var rows = tasks.AsEnumerable();
            var active = rows.Where(r => !IsStatus(r, "completed") && !IsStatus(r, "cancelled")).ToArray();
            var completed = rows.Where(r => IsStatus(r, "completed")).ToArray();
            OpenTasks.Text = active.Length.ToString();
            TasksDone.Text = completed.Length.ToString();
            int counted = active.Length + completed.Length;
            int percentage = counted == 0 ? 0 : (completed.Length * 100 / counted);
            TaskProgressText.Text = percentage + "%";
            TaskProgressBar.Style["width"] = percentage + "%";
            TaskProgressBar.Attributes["aria-valuenow"] = percentage.ToString();

            DataTable habits = svc.Habits(userId);
            int doneToday = habits.AsEnumerable().Count(r => r["IsCompleted"] != DBNull.Value && Convert.ToBoolean(r["IsCompleted"]));
            HabitsDone.Text = doneToday + " / " + habits.Rows.Count;
            HabitList.DataSource = habits;
            HabitList.DataBind();
            NoHabits.Visible = habits.Rows.Count == 0;

            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            var overdue = active.Where(r => r["DueDate"] != DBNull.Value)
                .Where(r => Convert.ToDateTime(r["DueDate"]) < today)
                .OrderBy(r => Convert.ToDateTime(r["DueDate"]))
                .Take(6).ToArray();
            var todayTasks = active.Where(r => r["DueDate"] != DBNull.Value)
                .Where(r => Convert.ToDateTime(r["DueDate"]) >= today && Convert.ToDateTime(r["DueDate"]) < tomorrow)
                .OrderBy(r => Convert.ToDateTime(r["DueDate"]))
                .Take(6).ToArray();
            var upcoming = active.Where(r => r["DueDate"] != DBNull.Value)
                .Where(r => Convert.ToDateTime(r["DueDate"]) >= tomorrow)
                .OrderBy(r => Convert.ToDateTime(r["DueDate"]))
                .Take(4).ToArray();
            var unscheduled = active.Where(r => r["DueDate"] == DBNull.Value).Take(6).ToArray();
            BindRows(OverdueList, overdue, tasks);
            NoOverdue.Visible = overdue.Length == 0;
            BindRows(TaskList, todayTasks, tasks);
            NoTasks.Visible = todayTasks.Length == 0;
            BindRows(UnscheduledList, unscheduled, tasks);
            NoUnscheduled.Visible = unscheduled.Length == 0;
            BindRows(UpcomingList, upcoming, tasks);
            NoUpcoming.Visible = upcoming.Length == 0;

            DataTable goals = svc.Goals(userId);
            var activeGoals = goals.AsEnumerable().Where(r => !string.Equals(Convert.ToString(r["Status"]), "completed", StringComparison.OrdinalIgnoreCase)).Take(3).ToArray();
            BindRows(GoalList, activeGoals, goals);
            NoGoals.Visible = activeGoals.Length == 0;

            var recent = completed.Where(r => r["CompletedAt"] != DBNull.Value)
                .OrderByDescending(r => Convert.ToDateTime(r["CompletedAt"]))
                .Take(4).ToArray();
            BindRows(RecentList, recent, tasks);
            NoRecent.Visible = recent.Length == 0;
            XpTotal.Text = svc.XpTotal(userId).ToString();
        }

        private static bool IsStatus(DataRow row, string status)
        {
            return string.Equals(Convert.ToString(row["Tasks_Status"]), status, StringComparison.OrdinalIgnoreCase);
        }

        protected void HabitCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "complete", StringComparison.Ordinal)) return;

            int habitId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out habitId) || habitId < 1) return;

            try
            {
                bool completed = svc.CompleteHabit(Convert.ToInt32(Session["UserId"]), habitId);
                Session["DashboardHabitFeedback"] = completed
                    ? "Habit checked in for today."
                    : "This habit is already checked in for today.";
            }
            catch
            {
                Session["DashboardHabitFeedback"] = "Could not record this habit check-in. Please try again.";
            }

            Response.Redirect("Dashboard.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private static void BindRows(Repeater target, DataRow[] rows, DataTable source)
        {
            DataTable subset = source.Clone();
            foreach (DataRow row in rows) subset.ImportRow(row);
            target.DataSource = subset;
            target.DataBind();
        }
    }
}
