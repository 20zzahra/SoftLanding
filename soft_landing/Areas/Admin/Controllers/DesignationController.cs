using soft_landing.DAL.Contexts;

using Microsoft.AspNetCore.Mvc;

namespace soft_landing.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DesignationController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

    public DesignationController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public IActionResult Index()
        {
            return View();
        }
    }
}
