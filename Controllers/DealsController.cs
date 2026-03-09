using Microsoft.AspNetCore.Mvc;

namespace MiniCRM.Controllers
{
    public class DealsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
