using System;
using System.Web;
using System.Web.UI;

namespace Momentum.Web
{
    /// <summary>
    /// Applies a session-specific view-state key to every Web Forms page.
    /// This helps prevent cross-site request forgery through forged postbacks.
    /// </summary>
    public abstract class MomentumPage : Page
    {
        protected override void OnInit(EventArgs e)
        {
            if (Context != null && Session != null)
            {
                ViewStateUserKey = Session.SessionID;
                SessionSecurity.RestoreAuthenticatedSession(Context);
            }

            base.OnInit(e);
        }

        protected override void OnPreLoad(EventArgs e)
        {
            if (IsPostBack && !SessionSecurity.ValidateCsrfToken(Session, Request.Form["__MomentumCsrf"]))
                throw new HttpException(403, "The request could not be verified.");

            base.OnPreLoad(e);
        }
    }
}
