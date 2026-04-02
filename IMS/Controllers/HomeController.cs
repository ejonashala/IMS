using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers
{
    public class HomeController : Controller
    {
        // Faqja kryesore (publike)
        public IActionResult Index()
        {
            return View();
        }

        // Faqja Help (publike)
        public IActionResult Help()
        {
            return View();
        }
    }
}
