using System;
using System.Diagnostics;
using System.Web;

namespace RiversideGym.Legacy
{
    public class Global : HttpApplication
    {
        protected void Application_Error(object sender, EventArgs e)
        {
            var error = Server.GetLastError();
            Trace.TraceError("Unhandled error on {0}: {1}", Request.RawUrl, error);
        }
    }
}
