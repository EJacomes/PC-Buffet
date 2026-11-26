using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCBuffet.Models;

namespace PCBuffet.Controllers
{
    public class CPUController : Controller
    {

        private readonly PartsContext _PContext;

        private PartsContext Context { get; set; }

        public CPUController(PartsContext context, PartsContext ctx)
        {
            Context = ctx;
            _PContext = context;
        }

        public IActionResult CPUCoolerView()
        {
            var parts = _PContext.Parts.ToList();
            var cart = new CartInfo
            {
                NumbersOfParts = parts.Count(p => p.IsInCart)
            };

            var wish = new WishListInfo
            {
                itemCount = parts.Count(p => p.IsInWishList)
            };

            return View("~/Views/Home/CPUCoolerView.cshtml", (parts, cart, wish));
        }

        [HttpPost]
        public IActionResult CPUCoolerView(int id, Parts PartsInfo)
        {
            var part = _PContext.Parts.FirstOrDefault(a => a.PartsID == id);

            if (part == null)
            {
                return NotFound();
            }

            part.IsInCart = true;

            _PContext.Entry(part).State = EntityState.Modified;

            _PContext.SaveChanges();

            string partname = PartsInfo.PartName;
            double partPrice = PartsInfo.PartCost;
            string partbrand = PartsInfo.PartBrand;

            var newparts = Context.Parts.ToList();

            var CartItem = new CartInfo(partPrice, partname, partbrand)
            {
                NumbersOfParts = newparts.Count(p => p.IsInCart)
            };

            var wish = new WishListInfo
            {
                itemCount = newparts.Count(p => p.IsInWishList)
            };

            return View("~/Views/Home/CPUCoolerView.cshtml", (newparts, CartItem, wish));
        }

        [HttpPost]
        public IActionResult Wish2(int id, Parts PartsInfo)
        {
            var part = _PContext.Parts.FirstOrDefault(a => a.PartsID == id);

            if (part == null)
            {
                return NotFound();
            }

            part.IsInWishList = true;

            _PContext.Entry(part).State = EntityState.Modified;

            _PContext.SaveChanges();

            double partcost = PartsInfo.PartCost;
            string partname = PartsInfo.PartName;
            string partbrand = PartsInfo.PartBrand;

            var WishItem = new WishListInfo(partcost, partname, partbrand);

            return RedirectToAction("CPUView", "Home");
        }

    }
}
