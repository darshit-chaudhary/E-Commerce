using ECommerce.Areas.StripePayment.Models;
using ECommerce.Core.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace ECommerce.Areas.StripePayment.Controllers
{
    [Area("StripePayment")]
    public class CheckOutController : Controller
    {
        private readonly StripeSetting _stripeSetting;

        public CheckOutController(IOptions<StripeSetting> stripesetting)
        {
            _stripeSetting = stripesetting.Value;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CheckOut(List<Cart> cartData)
        {
            StripeConfiguration.ApiKey = _stripeSetting.SecretKey;
            var domain = "https://localhost:44313/";
            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + $"StripePayment/CheckOut/SuccessConfirmation",
                CancelUrl = domain + $"Identity/Account/Login",
                LineItems = new List<SessionLineItemOptions>(),
                Mode = "payment"

            };
            foreach (var item in cartData) 
            {
                var sessionListItem = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(Convert.ToInt32(item.Price) * item.Quantity)*100,
                        Currency = "INR",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.ProductName
                        }
                    },
                    Quantity = item.Quantity
                };
                options.LineItems.Add(sessionListItem);
            }
            var service = new SessionService();
            Session session = service.Create(options);
            TempData["Session"]= session.Id;
            Response.Headers.Add("Location", session.Url);
            return new StatusCodeResult(303);
        }

        [HttpGet]
        public IActionResult SuccessConfirmation()
        {
            var service = new SessionService();
            Session session = service.Get(TempData["Session"].ToString());
            if (session.PaymentStatus=="paid")
            {
                var transaction = session.PaymentIntentId.ToString();
                return View("Success");
            }
            return View("Login");
        }

        [HttpGet]
        public IActionResult Success()
        {

            return View();
        }
    }
}
