using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Momentum.BLL;

namespace Momentum.Web
{
    public class AchievementsPage : MomentumPage
    {
        private readonly Services svc = new Services();
        protected Label XpTotal, Level, LevelProgressText;
        protected Repeater UnlockedList, LockedList;
        protected Panel NoAchievements, UnlockedSection, LockedSection;
        protected HtmlGenericControl LevelProgressBar;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx", true); return; }
            if (!IsPostBack)
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                int xp = svc.XpTotal(userId);
                int level = 1 + xp / 100;
                int progress = xp % 100;
                XpTotal.Text = xp.ToString("N0");
                Level.Text = level.ToString();
                LevelProgressText.Text = (100 - progress).ToString() + " XP remaining";
                LevelProgressBar.Style["width"] = progress + "%";
                LevelProgressBar.Attributes["aria-valuenow"] = progress.ToString();

                DataTable catalog = svc.AchievementCatalog(userId);
                if (!catalog.Columns.Contains("ProgressPercent")) catalog.Columns.Add("ProgressPercent", typeof(int));
                foreach (DataRow row in catalog.Rows)
                {
                    int required = Math.Max(1, Convert.ToInt32(row["RequirementValue"]));
                    int current = Math.Max(0, Convert.ToInt32(row["CurrentProgress"]));
                    row["ProgressPercent"] = Math.Min(100, current * 100 / required);
                }

                DataTable unlocked = Subset(catalog, true);
                DataTable locked = Subset(catalog, false);
                UnlockedList.DataSource = unlocked;
                UnlockedList.DataBind();
                LockedList.DataSource = locked;
                LockedList.DataBind();
                NoAchievements.Visible = catalog.Rows.Count == 0;
                UnlockedSection.Visible = unlocked.Rows.Count > 0;
                LockedSection.Visible = locked.Rows.Count > 0;
            }
        }

        protected string RequirementText(object typeValue, object requirementValue)
        {
            string type = Convert.ToString(typeValue).Replace("_", " ").ToLowerInvariant();
            string count = Convert.ToString(requirementValue);
            if (type.Contains("task")) return "Complete " + count + (count == "1" ? " task" : " tasks");
            if (type.Contains("habit")) return "Record " + count + (count == "1" ? " habit check-in" : " habit check-ins");
            if (type.Contains("xp") || type.Contains("experience")) return "Earn " + count + " XP";
            if (type.Contains("streak")) return "Build a " + count + " day streak";
            if (type.Contains("goal")) return "Complete " + count + (count == "1" ? " goal" : " goals");
            return "Reach " + count + " " + Convert.ToString(typeValue).Replace("_", " ");
        }

        private static DataTable Subset(DataTable source, bool unlocked)
        {
            DataTable result = source.Clone();
            foreach (DataRow row in source.Rows)
                if ((row["UnlockedAt"] != DBNull.Value) == unlocked) result.ImportRow(row);
            return result;
        }
    }
}
