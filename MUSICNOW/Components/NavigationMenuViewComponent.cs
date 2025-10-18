using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations;
using MUSICNOW.Models;
namespace MUSICNOW.Components
{
    public class NavigationMenuViewComponent : ViewComponent
    {
        private IMusicRepository repository;
        public NavigationMenuViewComponent(IMusicRepository repo)
        {
            repository = repo;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.SelectedCategory = RouteData?.Values["category"];
            return View(repository.Products
            .Select(x => x.Category)
            .Distinct()
            .OrderBy(x => x));
        }
    }

}
