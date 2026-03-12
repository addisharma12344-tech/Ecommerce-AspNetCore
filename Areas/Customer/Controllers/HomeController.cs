using Ecomm_project_112.DataAccess.Data;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models;
using Ecomm_Project_112.Models.ViewModels;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Claims;

namespace Ecomm_Project_112.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger,
            IUnitOfWork unitOfWork,ApplicationDbContext context)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _context = context;
        }
        public IActionResult Index(string searchTerm)
        {
            // Cart count
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claims != null)
            {
                var count = _unitOfWork.ShoppingCart
                    .GetAll(s => s.ApplicationUserId == claims.Value)
                    .Count();

                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }

            // Get products & orders
            var products = _unitOfWork.Product.GetAll().ToList();
            var orderDetails = _unitOfWork.OrderDetail.GetAll().ToList();

            // Calculate SoldCount
            foreach (var p in products)
            {
                p.SoldCount = orderDetails
                                .Where(od => od.ProductId == p.Id)
                                .Sum(od => od.Count);
            }

            // ?? Find least sold product
            var leastSoldProduct = products
                                    .OrderBy(p => p.SoldCount)
                                    .FirstOrDefault();

            // ?? Apply 10% discount (simple)
            if (leastSoldProduct != null)
            {
                leastSoldProduct.Price100 *= 0.9;
            }

            // ?? Search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    p.Title.Contains(searchTerm) ||
                    p.Author.Contains(searchTerm) ||
                    p.ISBN.Contains(searchTerm)
                ).ToList();
            }

            // Show highest sold first
            var sortedProducts = products
                                .OrderByDescending(p => p.SoldCount)
                                .ToList();

            return View(sortedProducts);
        }

        //public IActionResult Index(string searchTerm)
        //{
        //    var claimsIdentity=(ClaimsIdentity)User.Identity;
        //    var claims= claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
        //    if (claims!=null)
        //    {
        //        var count=_unitOfWork.ShoppingCart.GetAll(s=>s.ApplicationUserId==claims.Value).ToList().Count;
        //        HttpContext.Session.SetInt32(SD.Ss_CartSessionCount,count);
        //    }
        //    // 1. Get all products
        //    IEnumerable<Product> productList = _unitOfWork.Product.GetAll();

        //    // 2. Filter the products based on the search term
        //    // The .Where() method automatically handles null/empty strings 
        //    // from the search box in a safe way for this simple operation.
        //    if (searchTerm != null)
        //    {
        //        productList = productList.Where(p =>
        //            p.Title.Contains(searchTerm) ||
        //            p.Author.Contains(searchTerm) ||
        //            p.ISBN.Contains(searchTerm)
        //        );
        //    }

        //    {
        //        //SoldCount
        //        var products = _unitOfWork.Product.GetAll().ToList();
        //        var orderDetails = _unitOfWork.OrderDetail.GetAll().ToList();

        //        foreach (var p in products)
        //        {
        //            p.SoldCount = orderDetails.Where(od => od.ProductId == p.Id).Sum(od => od.Count);
        //        }
        //        var sortPd = products.OrderByDescending(p => p.SoldCount).ToList();
        //        return View(sortPd);
        //    }//%%
        //}

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult Details(int id)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims != null)
            {
                var count = _unitOfWork.ShoppingCart.GetAll(s => s.ApplicationUserId == claims.Value).ToList().Count;
                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }

            var productInDb =_unitOfWork.Product.FirstOrDefault(p=>p.Id == id,includeProperties:"Category,CoverType");
            if (productInDb == null) return NotFound();
            var shoppingCart = new ShoppingCart()
            {
                Product = productInDb,
                ProductId = id
            };
            return View(shoppingCart);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)
        {
            shoppingCart.Id = 0;
            if (ModelState.IsValid)
            {
                var claimsIdentity = (ClaimsIdentity)(User.Identity);
                var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                if (claims == null) return NotFound();
                shoppingCart.ApplicationUserId = claims.Value;
                var shoppingCartIndDb = _unitOfWork.ShoppingCart.FirstOrDefault(s => s.ApplicationUserId == claims.Value && s.ProductId == shoppingCart.ProductId);
                if (shoppingCartIndDb == null)
                    _unitOfWork.ShoppingCart.Add(shoppingCart);
                else
                    shoppingCartIndDb.Count += shoppingCart.Count;
                _unitOfWork.Save();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                var productInDb = _unitOfWork.Product.FirstOrDefault(p => p.Id == shoppingCart.ProductId, includeProperties: "Category,CoverType");
                if (productInDb == null) return NotFound();
                var shoppingCartNew = new ShoppingCart()
                {
                    Product = productInDb,
                    ProductId = shoppingCart.ProductId
                };
                return View();
            }
        }
    }
}
