using Microsoft.AspNetCore.Mvc;

namespace MVC_APP.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
