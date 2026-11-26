using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCBuffet.Models;
using System.Diagnostics;

namespace PCBuffet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private PartsContext context {  get; set; }

        public HomeController(PartsContext ctx) => context = ctx;

        //public HomeController(ILogger<HomeController> logger)
        //{
            //_logger = logger;
        //}

        public IActionResult Index()
        {
            var Cart = new CartInfo();
            var Wish = new WishListInfo();
            return View((Cart, Wish));
        }

        public IActionResult CaseView() 
        {
            var parts = context.Parts.ToList();
            var cart = new CartInfo
            {
                NumbersOfParts = parts.Count(p => p.IsInCart)
            };

            var wish = new WishListInfo
            {
                itemCount = parts.Count(p => p.IsInWishList)
            };

            return View("~/Views/Home/CaseView.cshtml", (parts, cart, wish));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
