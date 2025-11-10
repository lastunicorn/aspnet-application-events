using System.Web.Mvc;

namespace DustInTheWind.AspNetApplicationEvents.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            return View();
        }
    }
}
