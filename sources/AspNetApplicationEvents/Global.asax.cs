using System;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace DustInTheWind.AspNetApplicationEvents
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        // ----------------------------------------------------------------------------------------
        // Application
        // ----------------------------------------------------------------------------------------

        protected void Application_Start()
        {
            TraceHelper.TraceMethod();

            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        public override void Init()
        {
            TraceHelper.TraceMethod();

            base.Init();
        }

        protected void Application_End(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        public override void Dispose()
        {
            TraceHelper.TraceMethod();

            base.Dispose();
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        // ----------------------------------------------------------------------------------------
        // User Session
        // ----------------------------------------------------------------------------------------

        protected void Session_Start(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Session_End(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        // ----------------------------------------------------------------------------------------
        // Request
        // ----------------------------------------------------------------------------------------

        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_AuthorizeRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostAuthorizeRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_ResolveRequestCache(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostResolveRequestCache(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostMapRequestHandler(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostRequestHandlerExecute(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_ReleaseRequestState(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostReleaseRequestState(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_UpdateRequestCache(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PostUpdateRequestCache(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Applcation_PreSendRequestHeaders(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }

        protected void Application_PreSendRequestContent(object sender, EventArgs e)
        {
            TraceHelper.TraceMethod();
        }
    }
}
