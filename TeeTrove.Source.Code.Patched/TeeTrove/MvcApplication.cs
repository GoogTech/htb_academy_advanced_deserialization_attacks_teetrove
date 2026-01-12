using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Xml.Serialization;
using TeeTrove.Authentication;

namespace TeeTrove;

public class MvcApplication : HttpApplication
{
	protected void Application_Start()
	{
		AreaRegistration.RegisterAllAreas();
		FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
		RouteConfig.RegisterRoutes(RouteTable.Routes);
		BundleConfig.RegisterBundles(BundleTable.Bundles);
	}

	// This function is automatically called after each HTTP request is authenticated and before it reaches pages or controllers, 
	// typically used to restore user sessions from “Remember Me” cookies or perform custom authentication.
	protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
	{
		// Retrieve the "Remember Me" cookie and the authentication cookie from the incoming HTTP request.
		HttpCookie rememberMeCookie = base.Request.Cookies[RememberMeUtil.REMEMBER_ME_COOKIE_NAME];
		HttpCookie authCookie = base.Request.Cookies[AuthCookieUtil.AUTH_COOKIE_NAME];

		// If a "Remember Me" cookie exists but the authentication cookie does not,
		// attempt to validate the "Remember Me" cookie and restore the user session.
		if (rememberMeCookie != null && authCookie == null)
		{
			// Validate the "Remember Me" cookie and retrieve the associated user.
			CustomMembershipUser customMembershipUser = RememberMeUtil.validateCookieAndReturnUser(rememberMeCookie.Value);

			// If the user is successfully validated, create a new signed authentication cookie
			// and add it to the HTTP response, effectively logging the user back in.
			if (customMembershipUser != null)
			{
				authCookie = AuthCookieUtil.createSignedCookie(customMembershipUser);
				base.Response.Cookies.Add(authCookie);
			}
		}

		// If there is still no valid authentication cookie, or it fails validation,
		// exit without authenticating the user.
		if (authCookie == null || !AuthCookieUtil.validateSignedCookie(authCookie.Value))
		{
			return;
		}

		// // Prepare to deserialize the session data stored inside the authentication cookie.
		// // --------------------------------------------------------------------------------------
		// // !!! BinaryFormatter is insecure and can lead to remote code execution vulnerabilities 
		// // if the input data is attacker-controlled.
		// // --------------------------------------------------------------------------------------
		// BinaryFormatter bf = new BinaryFormatter();
		// Session session = null;

		// --------------------------------------------------------------------------
		// Patched: Use XmlSerializer instead of BinaryFormatter for better security
		// --------------------------------------------------------------------------
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(Session));
		Session session = null;

		try
		{
			// Decode the Base64-encoded session data from the first part of the auth cookie.
			// Deserialize it back into a Session object using BinaryFormatter.
			// Notice that the first part which stored in `TTAUTH` cookie.
			MemoryStream ms = new MemoryStream(Convert.FromBase64String(authCookie.Value.Split('.')[0]));
			// // ---------------------------------------------------------------------------
			// // !!! Vulnerable deserialization using BinaryFormatter
			// // Notice that an attacker who can control the content of the `TTAUTH` cookie
			// // ---------------------------------------------------------------------------
			// session = (Session)bf.Deserialize(ms);

			// --------------------------------------------------------------------------
			// Patched: Use XmlSerializer instead of BinaryFormatter for better security
			// --------------------------------------------------------------------------
			session = (Session)xmlSerializer.Deserialize(ms);

			// If the session is valid and not expired, create a CustomPrincipal (user identity)
			// and assign it to the current HTTP context so the user is recognized as authenticated.
			if (!session.IsExpired())
			{
				CustomPrincipal principal = new CustomPrincipal(session.Username)
				{
					Id = session.Id,
					Username = session.Username
				};
				HttpContext.Current.User = principal;
			}
		}
		catch (Exception)
		{
			// Silently handle any deserialization or authentication errors.
		}
	}
}
