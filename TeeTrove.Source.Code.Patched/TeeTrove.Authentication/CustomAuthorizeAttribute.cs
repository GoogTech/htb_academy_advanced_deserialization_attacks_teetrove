using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace TeeTrove.Authentication;

public class CustomAuthorizeAttribute : AuthorizeAttribute
{
	protected virtual CustomPrincipal CurrentUser => HttpContext.Current.User as CustomPrincipal;

	protected override bool AuthorizeCore(HttpContextBase httpContext)
	{
		return CurrentUser != null;
	}

	protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
	{
		filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
		{
			controller = "Auth",
			action = "Login"
		}));
	}
}
