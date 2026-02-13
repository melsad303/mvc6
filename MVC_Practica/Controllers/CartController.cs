using Microsoft.AspNetCore.Mvc;

namespace MVC_Practica.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
