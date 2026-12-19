using System;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace Momentum.Web
{
    public class SiteMaster : MasterPage
    {
        protected PlaceHolder SignedIn; protected Label UserLabel; protected Literal AvatarInitial; protected HtmlGenericControl appBody;
        protected HtmlAnchor NavDay,NavTasks,NavHabits,NavCalendar,NavGoals,NavAnalytics,NavJournal,NavAchievements,NavSettings;
        public string CsrfTokenValue => SessionSecurity.GetCsrfToken(Session);
        protected void Page_Load(object sender, EventArgs e)
        {
            SessionSecurity.GetCsrfToken(Session);
            bool authenticated = Session["UserId"] != null;
            SignedIn.Visible = authenticated;
            if (authenticated)
            {
                string name = Convert.ToString(Session["FullName"]);
                UserLabel.Text = Server.HtmlEncode(name);
                AvatarInitial.Text = Server.HtmlEncode(string.IsNullOrWhiteSpace(name) ? "M" : name.Substring(0, 1).ToUpperInvariant());
            }

            string page = Path.GetFileName(Request.Path).ToLowerInvariant();
            HtmlAnchor active = page == "tasks.aspx" ? NavTasks : page == "habits.aspx" ? NavHabits : page == "calendar.aspx" ? NavCalendar : page == "goals.aspx" ? NavGoals : page == "analytics.aspx" ? NavAnalytics : page == "journal.aspx" ? NavJournal : page == "achievements.aspx" ? NavAchievements : page == "settings.aspx" ? NavSettings : NavDay;
            active.Attributes["class"] = "nav-link active";
            active.Attributes["aria-current"] = "page";
            bool authPage = page == "login.aspx" || page == "register.aspx" || page == "error.aspx";
            appBody.Attributes["class"] = authPage ? "auth-layout" : "app-layout-page";
        }

        protected void SignOut_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
