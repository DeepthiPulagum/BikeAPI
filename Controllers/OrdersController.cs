using Microsoft.AspNetCore.Mvc;

namespace BikeAPI.Controllers
{
    public class OrdersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
