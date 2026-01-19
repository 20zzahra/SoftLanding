using Microsoft.AspNetCore.Mvc;

namespace soft_landing.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
