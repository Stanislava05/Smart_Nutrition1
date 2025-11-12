using Microsoft.AspNetCore.Mvc;

namespace Smart_Nutrition.Controllers
{
    public class ApiController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
