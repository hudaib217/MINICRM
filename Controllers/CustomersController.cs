using Microsoft.AspNetCore.Mvc;

namespace MiniCRM.Controllers
{
    public class CustomersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
