using Microsoft.AspNetCore.Mvc;

namespace Day02_Controller.Controllers
{
    public class OtherController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "Message từ action Index của Other truyền đến view";
            return View();
        }

        public IActionResult View2()
        {
            return View();
        }
    }
}
