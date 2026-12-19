using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Momentum.BLL;

namespace Momentum.Web
{
    public class CalendarPage : MomentumPage
    {
        private readonly Services svc = new Services();
        protected TextBox MonthInput;
        protected Label MonthTitle, SelectedDateLabel;
        protected Repeater Days, List;
        protected Panel Empty;
        private int UserId => Convert.ToInt32(Session["UserId"]);
        private DateTime SelectedDate
        {
            get
            {
                DateTime selected;
                return DateTime.TryParseExact(Convert.ToString(ViewState["CalendarSelectedDate"]), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out selected)
                    ? selected.Date : DateTime.Today;
            }
            set { ViewState["CalendarSelectedDate"] = value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx", true); return; }
            if (!IsPostBack)
            {
                DateTime today = DateTime.Today;
                MonthInput.Text = today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
                SelectedDate = today;
                BindMonth();
            }
        }

        protected void MonthChanged(object sender, EventArgs e)
        {
            DateTime month;
            if (!DateTime.TryParseExact(MonthInput.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out month)) month = DateTime.Today;
            SelectedDate = new DateTime(month.Year, month.Month, 1);
            BindMonth();
        }

        protected void PreviousMonth_Click(object sender, EventArgs e) { ChangeMonth(-1); }
        protected void NextMonth_Click(object sender, EventArgs e) { ChangeMonth(1); }
        protected void Today_Click(object sender, EventArgs e)
        {
            SelectedDate = DateTime.Today;
            MonthInput.Text = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            BindMonth();
        }

        private void ChangeMonth(int offset)
        {
            DateTime month;
            if (!DateTime.TryParseExact(MonthInput.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out month)) month = DateTime.Today;
            month = new DateTime(month.Year, month.Month, 1).AddMonths(offset);
            MonthInput.Text = month.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            SelectedDate = month;
            BindMonth();
        }

        protected void DayCommand(object sender, RepeaterCommandEventArgs e)
        {
            DateTime date;
            if (e.CommandName != "select" || !DateTime.TryParseExact(Convert.ToString(e.CommandArgument), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date)) return;
            SelectedDate = date.Date;
            MonthInput.Text = date.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            BindMonth();
        }

        private void BindMonth()
        {
            DateTime month;
            if (!DateTime.TryParseExact(MonthInput.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out month)) month = DateTime.Today;
            DateTime start = new DateTime(month.Year, month.Month, 1);
            DateTime end = start.AddMonths(1);

            // Uses the existing, ownership-scoped calendar query; filtering selected-day rows stays in presentation code.
            DataTable tasks = svc.CalendarTasks(UserId, start, end);
            DateTime selected = SelectedDate;
            if (selected < start || selected >= end) { selected = start; SelectedDate = selected; }

            MonthTitle.Text = start.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
            SelectedDateLabel.Text = selected.ToString("dddd, MMMM d", CultureInfo.CurrentCulture);
            List.DataSource = tasks.AsEnumerable().Where(row => Convert.ToDateTime(row["DueDate"]).Date == selected.Date).CopyToDataTableOrEmpty(tasks);
            List.DataBind();
            Empty.Visible = List.Items.Count == 0;

            var cells = new List<CalendarDay>();
            int offset = (int)start.DayOfWeek;
            DateTime gridStart = start.AddDays(-offset);
            for (int i = 0; i < 42; i++)
            {
                DateTime day = gridStart.AddDays(i);
                int count = tasks.AsEnumerable().Count(row => Convert.ToDateTime(row["DueDate"]).Date == day.Date);
                string css = (day.Month == start.Month ? "" : "is-outside")
                    + (day.Date == DateTime.Today ? " is-today" : "")
                    + (day.Date == selected.Date ? " is-selected" : "");
                cells.Add(new CalendarDay
                {
                    DateKey = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    DayNumber = day.Day,
                    TaskCount = count,
                    CellClass = css.Trim(),
                    AccessibleLabel = day.ToString("dddd, MMMM d", CultureInfo.CurrentCulture) + (count == 0 ? ", no tasks" : ", " + count + (count == 1 ? " task" : " tasks"))
                });
            }
            Days.DataSource = cells;
            Days.DataBind();
        }

        private sealed class CalendarDay
        {
            public string DateKey { get; set; }
            public int DayNumber { get; set; }
            public int TaskCount { get; set; }
            public string CellClass { get; set; }
            public string AccessibleLabel { get; set; }
        }
    }

    internal static class CalendarDataTableExtensions
    {
        public static DataTable CopyToDataTableOrEmpty(this IEnumerable<DataRow> rows, DataTable template)
        {
            DataTable result = template.Clone();
            foreach (DataRow row in rows) result.ImportRow(row);
            return result;
        }
    }
}
