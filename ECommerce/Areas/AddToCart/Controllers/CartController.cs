using ECommerce.Core.Domain;
using ECommerce.Service.IServices;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ECommerce.Areas.AddToCart.Controllers
{
    [Area("AddToCart")]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost]
        public IActionResult Insert(Cart addtocarts)
        {
            string result = string.Empty;
            try
            {
                result = _cartService.Insert(addtocarts);
            }
            catch (Exception)
            {

                throw;
            }
            return Json(result);
        }
        public IActionResult Delete(int id)
        {
            string result = string.Empty;
            try
            {
                result = _cartService.Delete(id);
            }
            catch (Exception)
            {

                throw;
            }
            return Json(result);
        }

        public IActionResult GetAll()
        {
            List<Cart> cartlist = new List<Cart>();
            try
            {
                cartlist = _cartService.GetAll();
            }
            catch (Exception)
            {
                throw;
            }
            return Json(cartlist); 
        }

        [HttpGet]
        public IActionResult ShowProductDetails(string cartdata)
        {
            var cartItems = JsonConvert.DeserializeObject<List<Cart>>(cartdata);
            return View(cartItems);
        }
    }
}
