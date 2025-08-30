using Microsoft.AspNetCore.Mvc;
using AspNet_Core_Empty_Pratik.Models;
namespace AspNet_Core_Empty_Pratik.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var vm = new HelloModel
            {
                Message = "ASP.NET Core MVC'ye Hoş Geldin!",
                Time = DateTime.Now
            };
            return View(vm);
        }
    }
}
