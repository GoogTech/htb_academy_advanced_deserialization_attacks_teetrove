using System.Linq;
using System.Web.Mvc;
using TeeTrove.Authentication;
using TeeTrove.Data;

namespace TeeTrove.Controllers;

[CustomAuthorize]
public class HomeController : Controller
{
	[AllowAnonymous]
	[HttpGet]
	public ActionResult Index()
	{
		using (DataContext dataContext = new DataContext())
		{
			base.ViewBag.Tees = dataContext.Tee.ToList();
		}
		return View();
	}

	[AllowAnonymous]
	[HttpGet]
	public ActionResult Privacy()
	{
		return View();
	}
}
