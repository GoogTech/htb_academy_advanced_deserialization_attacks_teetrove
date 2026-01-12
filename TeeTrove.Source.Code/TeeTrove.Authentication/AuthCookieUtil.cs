using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace TeeTrove.Authentication;

public class AuthCookieUtil
{
	public static readonly string AUTH_COOKIE_NAME = "TTAUTH";

	private static readonly string AUTH_COOKIE_SECRET = "916344019f88b8d93993afa72b593b9c";

	private static string createSHA256HashB64(string session_b64)
	{
		// Create a new instance of the SHA256 hashing algorithm.
		SHA256 s256 = SHA256.Create();
		// Compute the SHA-256 hash of the concatenation of session_b64 and a secret key (AUTH_COOKIE_SECRET).
		// This ensures the hash depends on both the session data and the secret, preventing tampering.
		byte[] hash = s256.ComputeHash(Encoding.ASCII.GetBytes(session_b64 + AUTH_COOKIE_SECRET));
		// Convert the resulting hash bytes into a Base64-encoded string for easier storage or comparison.
		return Convert.ToBase64String(hash);
	}

	public static HttpCookie createSignedCookie(CustomMembershipUser user)
	{
		Session session = new Session(user.Id, user.Username, user.Email, ((DateTimeOffset)DateTime.Now).ToUnixTimeMilliseconds());
		BinaryFormatter bf = new BinaryFormatter();
		MemoryStream ms = new MemoryStream();
		bf.Serialize(ms, session);
		string session_b64 = Convert.ToBase64String(ms.ToArray());
		string hash_b64 = createSHA256HashB64(session_b64);
		string authCookieVal = session_b64 + "." + hash_b64;
		HttpCookie authCookie = new HttpCookie(AUTH_COOKIE_NAME, authCookieVal);
		authCookie.HttpOnly = true;
		return authCookie;
	}

	public static bool validateSignedCookie(string cookie)
	{
		// Split the cookie string into parts using '.' as a delimiter.
		// Typically, the first part is the data, and the second part is the signature (hash).
		string[] tk = cookie.Split('.');
		// Generate a SHA-256 hash (Base64 encoded) from the first part of the cookie.
		// This represents the expected signature for validation.
		string hash_b64 = createSHA256HashB64(tk[0]);
		// Compare the computed hash with the provided hash (second part of the cookie).
		// Returns true if both match, indicating the cookie is valid and untampered.
		return string.Compare(hash_b64, tk[1]) == 0;
	}
}
