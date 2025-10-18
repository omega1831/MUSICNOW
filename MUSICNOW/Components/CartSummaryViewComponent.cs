using Microsoft.AspNetCore.Mvc;
using MUSICNOW.Models;
namespace MUSICNOW.Components
{
    public class CartSummaryViewComponent:ViewComponent
    {
        private Cart cart;
        public CartSummaryViewComponent(Cart cartService)
        {
            cart = cartService;
        }
        public IViewComponentResult Invoke()
        {
            return View(cart);
        }
    
    }
}
