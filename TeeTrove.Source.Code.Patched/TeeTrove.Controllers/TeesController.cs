using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.WebPages;
using System.Xml;
using System.Xml.Serialization;
using TeeTrove.Authentication;
using TeeTrove.Data;
using TeeTrove.Models;

namespace TeeTrove.Controllers;

[CustomAuthorize]
public class TeesController : Controller
{
	[HttpGet]
	public ActionResult Index()
	{
		// Initialize a string variable 'secret' with a specific value
		string secret = "DRkLwjUxe$w3Jhl";
		// Append another string to 'secret'
		secret += "6PTkmLDomG$16Ji";
		// Replace all occurrences of '$' with 'S' in 'secret'
		secret = secret.Replace("$", "S");
		// Append another encoded string segment to 'secret'
		secret += "t6OhkmOXodOc@`";
		// Replace '@' with 'A' and '`' with '=' to finalize the secret string
		secret = secret.Replace("`", "=").Replace("@", "A");
		// Call a custom function to process the secret string and return a byte array
		byte[] secret2 = CustomMembership.SecretFunction(secret);
		// Loop through each byte in the array and perform XOR + subtraction transformation
		for (int i = 0; i < secret2.Length; i++)
		{
			secret2[i] = (byte)((secret2[i] ^ 0x43) - 6);
		}
		// Process the transformed bytes using another custom function to get the final secret string
		string secret3 = CustomMembership.SecretFunction2(secret2);
		// If the result is empty, return null (possibly as a security check)
		if (secret3.Length == 0)
		{
			return null;
		}
		// Create a database context and retrieve all 'Tee' records for the current logged-in user
		using (DataContext dataContext = new DataContext())
		{
			base.ViewBag.Tees = dataContext.Tee
				.Where((Tee t) => t.UserId == ((CustomPrincipal)HttpContext.User).Id)
				.ToList();
		}
		// Return the corresponding view for this action
		return View();
	}

	[AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
	public ActionResult New()
	{
		if ("GET" == base.HttpContext.Request.HttpMethod)
		{
			return View();
		}
		string title = base.Request.Form["title"];
		string price = base.Request.Form["price"];
		if (!title.IsEmpty() && !price.IsEmpty())
		{
			using (DataContext dataContext = new DataContext())
			{
				CustomMembershipUser User = (CustomMembershipUser)Membership.GetUser(base.HttpContext.User.Identity.Name, userIsOnline: false);
				dataContext.Tee.Add(new Tee
				{
					UserId = User.Id,
					Title = title,
					Price = double.Parse(price),
					ImagePath = "/Content/Img/Tees/default.jpg"
				});
				dataContext.SaveChanges();
				return RedirectToAction("Index", "Home");
			}
		}
		return RedirectToAction("New", "Tees");
	}

	[HttpPost]
	[ValidateInput(false)]
	public ActionResult Import()
	{
		// Retrieve XML data from the form request
		string xml = base.Request.Form["xml"];
		// Retrieve the type name from the form request

		// ------------------------------------------------------
		// PATCHED: Fixed Insecure Deserialization Vulnerability
		// ------------------------------------------------------
		// string type = base.Request.Form["type"];

		// Check if the XML string is not empty
		if (!xml.IsEmpty())
		{
			// // Create an XmlSerializer for the specified type, with "Tee" as the root element
			// // -----------------------------------------------
			// // !!! `type`(string) which is user controlled !!!
			// // -----------------------------------------------
			// XmlSerializer xs = new XmlSerializer(Type.GetType(type), new XmlRootAttribute("Tee"));

			// ------------------------------------------------------
			// PATCHED: Fixed Insecure Deserialization Vulnerability
			// ------------------------------------------------------
			XmlSerializer xs = new XmlSerializer(typeof(Tee), new XmlRootAttribute("Tee"));

			try
			{
				// Deserialize the XML string into a Tee object
				// ----------------------------------------------
				// !!! `xml`(string) which is user controlled !!!
				// ----------------------------------------------
				Tee tee = (Tee)xs.Deserialize(new XmlTextReader(new StringReader(xml)));
				// Use a DataContext to interact with the database
				using (DataContext dataContext = new DataContext())
				{
					// Add a new Tee record to the database with default image path
					dataContext.Tee.Add(new Tee
					{
						UserId = tee.UserId,
						Title = tee.Title,
						ImagePath = "/Content/Img/Tees/default.jpg",
						Price = tee.Price
					});
					// Save the changes to the database
					dataContext.SaveChanges();
				}
				// Redirect to the Home controller's Index action after successful import
				return RedirectToAction("Index", "Home");
			}
			catch (Exception)
			{
				// Catch any exception but do not handle it (silent failure)
			}
		}
		// If XML is empty or deserialization fails, redirect to the Tees controller's Index action
		return RedirectToAction("Index", "Tees");
	}

	[HttpGet]
	public string Export(int Id)
	{
		Tee tee = null;
		using (DataContext dataContext = new DataContext())
		{
			tee = dataContext.Tee.Where((Tee t) => t.Id == Id).FirstOrDefault();
		}
		if (tee == null)
		{
			return "Tee not found";
		}
		MemoryStream ms = new MemoryStream();
		XmlSerializer xs = new XmlSerializer(tee.GetType(), new XmlRootAttribute("Tee"));
		xs.Serialize(ms, tee);
		base.Response.ContentType = "text/xml";
		return Encoding.ASCII.GetString(ms.ToArray());
	}
}
