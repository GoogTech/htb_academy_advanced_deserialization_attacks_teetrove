using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using TeeTrove.Authentication;

namespace TeeTrove.Controllers;

[CustomAuthorize]
public class AuthController : Controller
{
	[AllowAnonymous]
	[AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
	public ActionResult Login()
	{
		if ("GET" == base.HttpContext.Request.HttpMethod)
		{
			return View();
		}
		string username = base.Request.Form["username"];
		string password = base.Request.Form["password"];
		if (Membership.ValidateUser(username, password))
		{
			CustomMembershipUser user = (CustomMembershipUser)Membership.GetUser(username, userIsOnline: false);
			if (user != null)
			{
				base.Response.Cookies.Add(AuthCookieUtil.createSignedCookie(user));
				string rememberMe = base.Request.Form["rememberMe"];
				if (rememberMe != null)
				{
					// User checked the "Remember Me" box
					base.Response.Cookies.Add(RememberMeUtil.createCookie(user));
				}
				return RedirectToAction("Index", "Home");
			}
		}
		return RedirectToAction("Login", "Auth");
	}

	[HttpGet]
	public ActionResult Logout()
	{
		HttpCookie authCookie = new HttpCookie(AuthCookieUtil.AUTH_COOKIE_NAME, "");
		authCookie.Expires = DateTime.Now.AddYears(-1);
		base.Response.Cookies.Add(authCookie);
		return RedirectToAction("Login", "Auth");
	}
}
