using Microsoft.AspNetCore.Mvc;

namespace MyAI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}