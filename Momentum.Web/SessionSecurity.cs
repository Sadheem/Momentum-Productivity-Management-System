using System;
using System.Security.Cryptography;
using System.Web;
using System.Web.SessionState;

namespace Momentum.Web
{
    /// <summary>Rotates authenticated sessions and supplies per-session CSRF tokens.</summary>
    public static class SessionSecurity
    {
        private const string CsrfSessionKey = "Momentum.CsrfToken";
        private const string TransferCachePrefix = "Momentum.AuthTransfer.";

        private sealed class AuthenticatedSession
        {
            public int UserId { get; set; }
            public string FullName { get; set; }
        }

        public static void BeginAuthenticatedSession(HttpContext context, int userId, string fullName)
        {
            if (context == null || context.Session == null) throw new InvalidOperationException("Session state is unavailable.");

            string newSessionId = new SessionIDManager().CreateSessionID(context);
            HttpRuntime.Cache.Insert(TransferCachePrefix + newSessionId,
                new AuthenticatedSession { UserId = userId, FullName = fullName ?? string.Empty },
                null, DateTime.Now.AddMinutes(2), System.Web.Caching.Cache.NoSlidingExpiration);

            context.Session.Clear();
            context.Session.Abandon();

            // SessionStateModule releases/abandons the old session later in the request.
            // Save the replacement cookie immediately before headers are sent so it wins.
            context.Response.AddOnSendingHeaders(delegate(HttpContext responseContext)
            {
                bool redirected, cookieAdded;
                new SessionIDManager().SaveSessionID(responseContext, newSessionId, out redirected, out cookieAdded);
            });
        }

        public static void RestoreAuthenticatedSession(HttpContext context)
        {
            if (context == null || context.Session == null) return;
            string key = TransferCachePrefix + context.Session.SessionID;
            var transfer = HttpRuntime.Cache.Remove(key) as AuthenticatedSession;
            if (transfer == null) return;

            context.Session["UserId"] = transfer.UserId;
            context.Session["FullName"] = transfer.FullName;
        }

        public static string GetCsrfToken(HttpSessionState session)
        {
            if (session == null) throw new InvalidOperationException("Session state is unavailable.");
            string token = session[CsrfSessionKey] as string;
            if (IsValidToken(token)) return token;

            byte[] bytes = new byte[32];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            token = Convert.ToBase64String(bytes);
            session[CsrfSessionKey] = token;
            return token;
        }

        public static bool ValidateCsrfToken(HttpSessionState session, string suppliedToken)
        {
            if (session == null || !IsValidToken(suppliedToken)) return false;
            string expectedToken = session[CsrfSessionKey] as string;
            if (!IsValidToken(expectedToken)) return false;
            try
            {
                return FixedTimeEquals(Convert.FromBase64String(expectedToken), Convert.FromBase64String(suppliedToken));
            }
            catch (FormatException) { return false; }
        }

        private static bool IsValidToken(string token)
        {
            if (string.IsNullOrEmpty(token) || token.Length > 64) return false;
            try { return Convert.FromBase64String(token).Length == 32; }
            catch (FormatException) { return false; }
        }

        private static bool FixedTimeEquals(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != 32 || right.Length != 32) return false;
            int difference = 0;
            for (int i = 0; i < 32; i++) difference |= left[i] ^ right[i];
            return difference == 0;
        }
    }
}
