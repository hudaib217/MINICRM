using Microsoft.AspNetCore.Mvc;

namespace MiniCRM.Controllers
{
    public class LeadsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
