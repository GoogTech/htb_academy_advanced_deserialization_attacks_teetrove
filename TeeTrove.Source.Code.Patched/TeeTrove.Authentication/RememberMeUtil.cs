using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.Security;
using Newtonsoft.Json;

namespace TeeTrove.Authentication;

public class RememberMeUtil
{
	public static readonly string REMEMBER_ME_COOKIE_NAME = "TTREMEMBER";

	private static Random random = new Random();

	// -----------------------------------------------------
	// PATCHED CODE USING JWT INSTEAD OF JSON SERIALIZATION
	// -----------------------------------------------------
	private static readonly byte[] JWT_SECRET = Encoding.UTF8.GetBytes("Gc#623Fq234J!^dE");

	// This function is called to create a new “Remember Me” cookie for a user, 
	// typically after login or when restoring a session to keep the user signed in.
	public static HttpCookie createCookie(CustomMembershipUser user)
	{
		// // Create a new RememberMe object containing the username and token for the given user.
		// RememberMe rememberMe = new RememberMe(user.Username, user.RememberToken);
		// // Serialize the RememberMe object into a JSON string for storage in the cookie.
		// string jsonString = JsonConvert.SerializeObject(rememberMe);
		// // Create a new HTTP cookie with the predefined cookie name and the serialized JSON value.
		// HttpCookie cookie = new HttpCookie(REMEMBER_ME_COOKIE_NAME, jsonString);
		// // Mark the cookie as HttpOnly to prevent client-side JavaScript from accessing it.
		// cookie.HttpOnly = true;
		// // Set the cookie expiration date to 30 days from now, allowing the user to stay logged in.
		// cookie.Expires = DateTime.Now.AddDays(30.0);
		// // Return the configured "Remember Me" cookie.
		// return cookie;
		
		// -----------------------------------------------------
		// PATCHED CODE USING JWT INSTEAD OF JSON SERIALIZATION
		// -----------------------------------------------------
		// Create a JWT (JSON Web Token) using the JwtBuilder
		string jwt = JwtBuilder.Create()
							    // Specify the HMAC-SHA256 algorithm for signing the JWT
							   .WithAlgorithm(new HMACSHA256Algorithm())
							    // Provide the secret key used for signing
							   .WithSecret(JWT_SECRET)
							    // Add a custom claim "Username" with the user's username
							   .AddClaim("Username", user.Username)
							    // Add another custom claim "RememberToken" with the user's token
							   .AddClaim("RememberToken", user.RememberToken)
							    // Encode the JWT to generate the final token string
							   .Encode();

		// Create a new HTTP cookie to store the JWT
		HttpCookie cookie = new HttpCookie(REMEMBER_ME_COOKIE_NAME, jwt);
		// Mark the cookie as secure so it is only sent over HTTPS
		cookie.Secure = true;
		// Mark the cookie as HttpOnly to prevent client-side scripts from accessing it
		cookie.HttpOnly = true;
		// Set the cookie to expire in 30 days from the current date and time
		cookie.Expires = DateTime.Now.AddDays(30.0);
		// Return the created cookie
		return cookie;
	}

	// This function is called when the application needs to validate a “Remember Me” cookie and return the corresponding user, 
	// typically during request authentication when the standard login cookie is missing or expired.
	public static CustomMembershipUser validateCookieAndReturnUser(string cookie)
	{
		try
		{
			// // Deserialize the JSON cookie string into a RememberMe object.
			// // TypeNameHandling.All allows type information to be included for proper deserialization.
			// // !!! WARNING:--------------------------------------------------------------------------------
			// // The code below is vulnerable to deserialization attacks (remote code execution / type
			// // injection) if 'cookie' contains attacker-controlled JSON including a malicious $type entry.
			// // --------------------------------------------------------------------------------------------
			// RememberMe rememberMe = (RememberMe)JsonConvert.DeserializeObject(cookie, new JsonSerializerSettings
			// {
			// 	// !!! WARNING:-------------------------------------------------------------------------------------------
			// 	// TypeNameHandling.All = include type names for all objects and arrays during (de)serialization.
			// 	// It enables polymorphic deserialization but also allows an attacker to control which types get created.
			// 	// -------------------------------------------------------------------------------------------------------
			// 	TypeNameHandling = TypeNameHandling.All
			// });
			// // Retrieve the user from the Membership system using the username from the cookie.
			// // The 'userIsOnline: false' parameter indicates that retrieving this user should not update their online status.
			// CustomMembershipUser User = (CustomMembershipUser)Membership.GetUser(rememberMe.Username, userIsOnline: false);
			// // Verify that the token stored in the user record matches the token from the cookie.
			// // If the tokens match, return the user object; otherwise, return null.
			// return (User.RememberToken == rememberMe.Token) ? User : null;

			// -----------------------------------------------------
			// PATCHED CODE USING JWT INSTEAD OF JSON SERIALIZATION
			// -----------------------------------------------------
			IDictionary<string, object> claims = JwtBuilder.Create()
							  .WithAlgorithm(new HMACSHA256Algorithm()) // Use HMAC-SHA256 algorithm
							  .WithSecret(JWT_SECRET) // Use the same secret key
							  .MustVerifySignature() // Ensure the signature is verified
							  .Decode<IDictionary<string, object>>(cookie); // Decode the JWT into a dictionary of claims
			CustomMembershipUser User = (CustomMembershipUser)Membership.GetUser(claims["Username"].ToString(), userIsOnline: false);
			return (User.RememberToken == claims["RememberToken"].ToString()) ? User : null;
		}
		catch (Exception)
		{
			// If any exception occurs (e.g., invalid JSON or missing user), return null.
			return null;
		}
	}
}
