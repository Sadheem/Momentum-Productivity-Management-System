using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Momentum.BLL;

namespace Momentum.Web
{
    public class SettingsPage : MomentumPage
    {
        private readonly Services svc = new Services();
        protected Label Message;
        protected DropDownList ThemeInput;
        protected HtmlInputCheckBox EmailInput, BrowserInput, RemindersInput;
        private int UserId => Convert.ToInt32(Session["UserId"]);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null) { Response.Redirect("Login.aspx", true); return; }
            if (IsPostBack) return;
            var settings = svc.Settings(UserId);
            ThemeInput.SelectedValue = "Dark";
            if (settings.Rows.Count > 0)
            {
                string savedTheme = Convert.ToString(settings.Rows[0]["Theme"]);
                ThemeInput.SelectedValue = string.Equals(savedTheme, "Light", StringComparison.OrdinalIgnoreCase) ? "Light" : "Dark";
                EmailInput.Checked = Convert.ToBoolean(settings.Rows[0]["EmailNotifications"]);
                BrowserInput.Checked = Convert.ToBoolean(settings.Rows[0]["BrowserNotifications"]);
                RemindersInput.Checked = Convert.ToBoolean(settings.Rows[0]["ReminderNotifications"]);
            }
            ApplySavedTheme();
        }

        protected void Save_Click(object sender, EventArgs e)
        {
            try
            {
                svc.SaveSettings(UserId, ThemeInput.SelectedValue, EmailInput.Checked, BrowserInput.Checked, RemindersInput.Checked);
                ApplySavedTheme();
                Message.CssClass = "alert alert-success d-block";
                Message.Text = "Preferences saved.";
            }
            catch
            {
                Message.CssClass = "alert alert-danger d-block";
                Message.Text = "Could not save settings.";
            }
        }

        private void ApplySavedTheme()
        {
            string theme = string.Equals(ThemeInput.SelectedValue, "Light", StringComparison.Ordinal) ? "light" : "dark";
            string script = "localStorage.setItem('momentum-theme','" + theme + "');document.documentElement.dataset.theme='" + theme + "';document.documentElement.dataset.themePreference='" + theme + "';";
            ClientScript.RegisterStartupScript(GetType(), "savedTheme", script, true);
        }
    }
}
