using Microsoft.AspNetCore.Mvc;

namespace MVC_APP.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
