using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PCBuffet.Models;
using System.IO;

namespace PCBuffet.Controllers
{
    public class CaseController : Controller
    {
        private readonly PartsContext _PContext;

        private PartsContext Context { get; set; }

        public CaseController(PartsContext context, PartsContext ctx)
        {
             Context = ctx;
            _PContext = context;
        }

        public IActionResult CPUView()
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

            return View("~/Views/Home/CPUView.cshtml", (parts, cart, wish));
        }

        [HttpPost]
        public IActionResult CPUView(int id, Parts PartsInfo)
        {
            //goes to CaseView while calling the method to put the price in the total and changing IsInCart to true
            var part = _PContext.Parts.FirstOrDefault(a => a.PartsID == id);

            if (part == null)
            {
                return NotFound();
            }

            part.IsInCart = true;

            _PContext.Entry(part).State = EntityState.Modified;

            _PContext.SaveChanges();

            //add the models used for calcuating total cost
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

            return View("~/Views/Home/CPUView.cshtml", (newparts, CartItem, wish));
        }

        //add the wishlist method
        [HttpPost]
        public IActionResult Wish(int id, Parts PartsInfo)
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

            return RedirectToAction("CaseView", "Home");

        }


    }
}
