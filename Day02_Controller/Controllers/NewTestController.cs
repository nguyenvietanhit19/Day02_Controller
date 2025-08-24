using Microsoft.AspNetCore.Mvc;

namespace Day02_Controller.Controllers
{
    public class NewTestController : Controller
    {
        public IActionResult Index()
        {
           
            return RedirectToAction("Index", "Other");
        }

        public IActionResult View2()
        {
            return View();
        }
    }
}
