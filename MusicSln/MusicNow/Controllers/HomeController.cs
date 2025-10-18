using Microsoft.AspNetCore.Mvc;
namespace MusicNow.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
