using System;
using System.Diagnostics;

namespace Momentum.Web
{
    /// <summary>Returns validation feedback while keeping infrastructure details server-side.</summary>
    public static class SafeUi
    {
        public static string MessageFor(Exception error)
        {
            if (error is ArgumentException)
                return error.Message;

            Trace.TraceError("Momentum request failed: {0}", error);
            return "Could not complete that request. Please try again.";
        }
    }
}
