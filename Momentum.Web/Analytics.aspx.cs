using System;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Momentum.BLL;

namespace Momentum.Web
{
    public class AnalyticsPage : MomentumPage
    {
        private readonly Services svc = new Services();
        protected Repeater Stats;
        protected HiddenField ChartData;
        protected DropDownList PeriodInput;
        protected Label PeriodTitle;
        protected Panel ChartPanel, NoActivity;
        private int UserId => Convert.ToInt32(Session["UserId"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx", true); return; }
            if (!IsPostBack) BindPeriod();
        }

        protected void PeriodChanged(object sender, EventArgs e) { BindPeriod(); }

        private void BindPeriod()
        {
            bool monthly = PeriodInput.SelectedValue == "monthly";
            DateTime today = DateTime.Today;
            DataTable table = monthly
                ? svc.MonthlyStats(UserId, new DateTime(today.Year, today.Month, 1), new DateTime(today.Year, today.Month, 1).AddMonths(1))
                : svc.WeeklyStats(UserId);

            PeriodTitle.Text = monthly ? "Monthly activity" : "Weekly activity";
            Stats.DataSource = table;
            Stats.DataBind();
            var values = table.AsEnumerable().Select(row => new
            {
                day = monthly ? Convert.ToDateTime(row["DayDate"]).ToString("d") : Convert.ToDateTime(row["DayDate"]).ToString("ddd"),
                tasks = Convert.ToInt32(row["TasksDone"]),
                habits = Convert.ToInt32(row["HabitsDone"])
            }).ToArray();
            ChartData.Value = new JavaScriptSerializer().Serialize(values);
            bool hasActivity = values.Any(value => value.tasks > 0 || value.habits > 0);
            ChartPanel.Visible = hasActivity;
            NoActivity.Visible = !hasActivity;
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (!ChartPanel.Visible) return;
            string data = ChartData.Value;
            bool monthly = PeriodInput.SelectedValue == "monthly";
            string script = "window.addEventListener('DOMContentLoaded',function(){window.MomentumDrawActivity('activityChart'," + data + "," + (monthly ? "true" : "false") + ");});";
            ClientScript.RegisterStartupScript(GetType(), "activityChart", script, true);
        }
    }
}
