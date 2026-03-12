using Ecomm_project_112.DataAccess.Repository;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models;
using Ecomm_Project_112.Models.ViewModels;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Stripe;
using Stripe.Climate;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Umbraco.Core.Services;
namespace Ecomm_Project_112.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitofwork;
        private static bool isEmailConfirm = false;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ISmsService _smsService;
        public CartController(IUnitOfWork unitOfWork, IEmailSender emailSender, UserManager<IdentityUser> userManager, ISmsService smsService)
        {
            _unitofwork = unitOfWork;
            _emailSender = emailSender;

            _userManager = userManager;

            _smsService = smsService;
        }
        [BindProperty]
        public ShoppingCartVM ShoppingCartVM { get; set; }
        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null)
            {
                ShoppingCartVM = new ShoppingCartVM()
                {
                    ListCart = new List<ShoppingCart>(),
                };
                return View(ShoppingCartVM);
            }
            //**
            var count = _unitofwork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            //**
            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitofwork.ShoppingCart.GetAll(s => s.ApplicationUserId == claims.Value, includeProperties: "Product"),
                OrderHeader = new OrderHeader()
            };
            ShoppingCartVM.OrderHeader.OrderTotal = 0;
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
            foreach (var list in ShoppingCartVM.ListCart)
            {
                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
                ShoppingCartVM.OrderHeader.OrderTotal += (list.Count * list.Price);
                if (list.Product.Description.Length > 100)
                {
                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
                }
            }
            //Email Confirm
            if (!isEmailConfirm)
            {
                ViewBag.EmailMessage = "Emailm has been sent but first of all verify ur email";
                ViewBag.EmailCSS = "text-danger";
                isEmailConfirm = false;
            }
            else
            {
                ViewBag.EmailMessage = "Email must be confirm for authorize customer";
                ViewBag.EmailCSS = "text-danger";
            }
            return View(ShoppingCartVM);
        }
        [HttpPost]
        [ActionName("Index")]
        public async Task<IActionResult> IndexPost()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            var user = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
            if (user == null)
                ModelState.AddModelError(string.Empty, "Email khalii h!!!");
            else
            {
                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code },
                    protocol: Request.Scheme);
                int orderNumber = ShoppingCartVM.OrderHeader.Id;
                string trackingNumber = ShoppingCartVM.OrderHeader.TrackingNumber ?? "Will be updated soon";
                await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult plus(int id)
        {
            var cart = _unitofwork.ShoppingCart.Get(id);
            cart.Count += 1;
            _unitofwork.Save();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult minus(int id)
        {
            var cart = _unitofwork.ShoppingCart.Get(id);
            if (cart.Count == 1)
                cart.Count = 1;
            else
                cart.Count -= 1;
            _unitofwork.Save();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult delete(int id)
        {
            var cart = _unitofwork.ShoppingCart.Get(id);
            _unitofwork.ShoppingCart.Remove(cart);
            _unitofwork.Save();
            return RedirectToAction(nameof(Index));
        }
        // CartController.cs ke andar paste karein
        [HttpGet]
        public IActionResult ReOrder(int orderId)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;
            IEnumerable<OrderDetail> orderDetails = _unitofwork.OrderDetail.GetAll(u => u.OrderHeaderId == orderId);
            foreach (var item in orderDetails)
            {
                ShoppingCart cartFromDb = _unitofwork.ShoppingCart.FirstOrDefault(
                    u => u.ApplicationUserId == userId && u.ProductId == item.ProductId);
                if (cartFromDb == null)
                {
                    ShoppingCart cart = new ShoppingCart()
                    {
                        ProductId = item.ProductId,
                        ApplicationUserId = userId,
                        Count = item.Count
                    };
                    _unitofwork.ShoppingCart.Add(cart);
                }
                else
                {
                    cartFromDb.Count += item.Count;
                }
            }
            _unitofwork.Save();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult summary(string selectedItems)
        {
            var claimsIdentitiy = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentitiy.FindFirst(ClaimTypes.NameIdentifier);
            //CHECK BOX
            var selectIds = selectedItems?.Split(',').Select(int.Parse).ToList();
            if (selectIds == null || !selectIds.Any())
                return RedirectToAction("Index");
            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitofwork.ShoppingCart.GetAll(s => s.ApplicationUserId == claims.Value && selectIds.Contains(s.Id), includeProperties: "Product"),
                OrderHeader = new OrderHeader()
            };

            //**

            //**Select Adreess

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            var addresslist = _unitofwork.OrderHeader.GetAll(al => al.ApplicatonUserId == userId).ToList();
            ViewBag.Addresslist = addresslist;
            //***
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
            foreach (var list in ShoppingCartVM.ListCart)
            {
                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
                if (list.Product.Description.Length > 100)
                {
                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
                }
            }
            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
            ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddress;
            ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
            ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
            ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;
            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;
            return View(ShoppingCartVM);
        }
        [HttpPost]
        public IActionResult SaveAddress(OrderHeader orderHeader)
        {
            orderHeader.ApplicatonUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
            _unitofwork.OrderHeader.Add(orderHeader);
            _unitofwork.Save();
            return RedirectToAction("summary");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("summary")]
        public IActionResult summaryPost(string stripeToken, string selectedItems)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;//user
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if (claims == null) return NotFound();
            var selectIds = selectedItems?.Split(',').Select(id => int.Parse(id.Trim())).ToList();
            //If NUll Redirect Back
            if (selectIds == null || !selectIds.Any())
            {
                TempData["Error"] = "No items selected for checkout.";
                return RedirectToAction("Index");
            }
            ShoppingCartVM.ListCart = _unitofwork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value, includeProperties: "Product");
            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
            ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusPending;
            ShoppingCartVM.OrderHeader.OrderStatus = SD.PaymentStatusPending;
            ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
            ShoppingCartVM.OrderHeader.ApplicatonUserId = claims.Value;
            _unitofwork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitofwork.Save();
            foreach (var list in ShoppingCartVM.ListCart)
            {
                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
                ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);
                OrderDetail orderDetail = new OrderDetail()
                {
                    ProductId = list.ProductId,
                    OrderHeaderId = ShoppingCartVM.OrderHeader.Id,
                    Price = list.Price,
                    Count = list.Count,
                };
                _unitofwork.OrderDetail.Add(orderDetail);
                _unitofwork.Save();
            }
            _unitofwork.ShoppingCart.RemoveRange(ShoppingCartVM.ListCart);
            _unitofwork.Save();
            //***
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, 0); //*** 
            //Stripe Payment if
            if (stripeToken == null)
            {
                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusDelayPayment;
                ShoppingCartVM.OrderHeader.PaymentDueDate = DateTime.Now.AddDays(30);
                ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
            }
            else
            {
                var options = new ChargeCreateOptions()
                {
                    Amount = Convert.ToInt32(ShoppingCartVM.OrderHeader.OrderTotal),
                    Currency = "usd",
                    Description = "Order Id:" + ShoppingCartVM.OrderHeader.Id,
                    Source = stripeToken
                };
                //Pymnt
                var service = new ChargeService(); Charge charge = service.Create(options);
                if (charge.BalanceTransactionId == null)
                {
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusRejected;
                }
                else
                    ShoppingCartVM.OrderHeader.TransactionId = charge.BalanceTransactionId;
                if (charge.Status.ToLower() == "succeeded")
                {
                    ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusApproved;
                    ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
                }
                _unitofwork.Save();
                /*  _emailSender.SendEmailAsync(ShoppingCartVM, ShoppingCartVM.OrderHeader.ApplicationUser.Email);
  */
            }
            return RedirectToAction("OrderConfirmation", "Cart", new { id = ShoppingCartVM.OrderHeader.Id }); //return View();
        }
        public async Task<IActionResult> OrderConfirmation(int id, int orderId)
        {
            // 1️⃣ Get OrderHeader ONCE
            var orderheader = _unitofwork.OrderHeader.FirstOrDefault(
                o => o.Id == id,
                includeProperties: "ApplicationUser"
            );
            if (orderheader == null)
            {
                return NotFound("Order Not Found");
            }
            // 2️⃣ Update Order Status
           orderheader.Name = orderheader.ApplicationUser?.Name ?? "Customer";
            orderheader.OrderStatus = SD.OrderStatusApproved;
            orderheader.PaymentStatus = SD.PaymentStatusApproved;
            _unitofwork.OrderHeader.Update(orderheader);
            _unitofwork.Save();
            // 3️⃣ Send Email
            if (!string.IsNullOrEmpty(orderheader.ApplicationUser?.Email))
            {
                string subject = "Order Confirmation - Your Order is Successfully Placed";
                string body = $@"
            <h2>Thank You for Your Order!</h2>
            <p>Order ID: <b>{orderheader.Id}</b></p>
            <p>Your Name: <b>{orderheader.Name}</b></p>
            <p>Order Date: <b>{orderheader.OrderDate}</b></p>
            <p>Total Amount: ₹ {orderheader.OrderTotal}</p>
            <p>Your order is placed.</p>";
                await _emailSender.SendEmailAsync(
                    orderheader.ApplicationUser.Email,subject,body ); 
            }
            var orderHeader = _unitofwork.OrderHeader.FirstOrDefault( u => u.Id == id,includeProperties: "ApplicationUser");
            if (orderHeader == null) return NotFound();
            string customerNumber = orderHeader.PhoneNumber;
            if (!customerNumber.StartsWith("+"))
            {
            customerNumber = "+91" + customerNumber;
            }
  // 4. Call the service
            if (!string.IsNullOrEmpty(customerNumber))
            {
                await _smsService.SendOrderConfirmationAsync(customerNumber, orderHeader.Id.ToString());
            }
            /*  if (orderHeader.ApplicationUser?.Email != null)
               {
                   await _smsService.SendEmailAsync(orderHeader.ApplicationUser.Email, orderHeader.Id.ToString());
               }*/
            await _smsService.MakeOrderConfirmationCallAsync(customerNumber, orderHeader.Id.ToString());
            return View(orderHeader);
        }
    }
}
//using Ecomm_project_112.DataAccess.Repository;
//using Ecomm_project_112.DataAccess.Repository.IRepository;
//using Ecomm_Project_112.Models;
//using Ecomm_Project_112.Models.ViewModels;
//using Ecomm_Project_112.Utility;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.WebUtilities;
//using Stripe;
//using Stripe.Climate;
//using System.Security.Claims;
//using System.Text;
//using System.Text.Encodings.Web;
//using Umbraco.Core.Services;


//namespace Ecomm_Project_112.Areas.Customer.Controllers
//{
//    [Area("Customer")]
//    [Authorize]
//    public class CartController : Controller
//    {
//        private readonly IUnitOfWork _unitofwork;
//        private static bool isEmailConfirm = false;
//        private readonly IEmailSender _emailSender;
//        private readonly UserManager<IdentityUser> _userManager;
//        private readonly ISmsService _smsService;

//        public CartController(IUnitOfWork unitOfWork, IEmailSender emailSender, UserManager<IdentityUser> userManager, ISmsService smsService)
//        {
//            _unitofwork = unitOfWork;
//            _emailSender = emailSender;
//            _userManager = userManager;
//            _smsService = smsService;
//        }
//        [BindProperty]
//        public ShoppingCartVM ShoppingCartVM { get; set; }
//        public IActionResult Index()
//        {
//            var claimsIdentity = (ClaimsIdentity)User.Identity;
//            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
//            if (claims == null)
//            {
//                ShoppingCartVM = new ShoppingCartVM()
//                {
//                    ListCart = new List<ShoppingCart>(),
//                };
//                return View(ShoppingCartVM);
//            }
//            //**
//            var count = _unitofwork.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
//            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
//            //**
//            ShoppingCartVM = new ShoppingCartVM()
//            {
//                ListCart = _unitofwork.ShoppingCart.GetAll(s => s.ApplicationUserId == claims.Value, includeProperties: "Product"),
//                OrderHeader = new OrderHeader()
//            };
//            ShoppingCartVM.OrderHeader.OrderTotal = 0;
//            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
//            foreach (var list in ShoppingCartVM.ListCart)
//            {
//                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
//                ShoppingCartVM.OrderHeader.OrderTotal += (list.Count * list.Price);
//                if (list.Product.Description.Length > 100)
//                {
//                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
//                }
//            }
//            //Email Confirm
//            if (!isEmailConfirm)
//            {
//                ViewBag.EmailMessage = "Emailm has been sent but first of all verify ur email";
//                ViewBag.EmailCSS = "text-danger";
//                isEmailConfirm = false;
//            }
//            else
//            {
//                ViewBag.EmailMessage = "Email must be confirm for authorize customer";
//                ViewBag.EmailCSS = "text-danger";
//            }
//            return View(ShoppingCartVM);
//        }
//        [HttpPost]
//        [ActionName("Index")]
//        public async Task<IActionResult> IndexPost()
//        {
//            var claimsIdentity = (ClaimsIdentity)User.Identity;
//            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
//            var user = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
//            if (user == null)
//                ModelState.AddModelError(string.Empty, "Email khalii h!!!");
//            else
//            {
//                var userId = await _userManager.GetUserIdAsync(user);
//                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
//                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
//                var callbackUrl = Url.Page(
//                    "/Account/ConfirmEmail",
//                    pageHandler: null,
//                    values: new { area = "Identity", userId = userId, code = code },
//                    protocol: Request.Scheme);
//                int orderNumber = ShoppingCartVM.OrderHeader.Id;
//                string trackingNumber = ShoppingCartVM.OrderHeader.TrackingNumber ?? "Will be updated soon";

//                await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
//                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

//            }
//            return RedirectToAction(nameof(Index));
//        }
//        public IActionResult plus(int id)
//        {
//            var cart = _unitofwork.ShoppingCart.Get(id);
//            cart.Count += 1;
//            _unitofwork.Save();
//            return RedirectToAction(nameof(Index));
//        }
//        public IActionResult minus(int id)
//        {
//            var cart = _unitofwork.ShoppingCart.Get(id);
//            if (cart.Count == 1)
//                cart.Count = 1;
//            else
//                cart.Count -= 1;
//            _unitofwork.Save();
//            return RedirectToAction(nameof(Index));
//        }
//        public IActionResult delete(int id)
//        {
//            var cart = _unitofwork.ShoppingCart.Get(id);
//            _unitofwork.ShoppingCart.Remove(cart);
//            _unitofwork.Save();
//            return RedirectToAction(nameof(Index));
//        }
//        // CartController.cs ke andar paste karein

//        [HttpGet]
//        public IActionResult ReOrder(int orderId)
//        {

//            var claimsIdentity = (ClaimsIdentity)User.Identity;
//            var userId = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier).Value;


//            IEnumerable<OrderDetail> orderDetails = _unitofwork.OrderDetail.GetAll(u => u.OrderHeaderId == orderId);

//            foreach (var item in orderDetails)
//            {


//                ShoppingCart cartFromDb = _unitofwork.ShoppingCart.FirstOrDefault(
//                    u => u.ApplicationUserId == userId && u.ProductId == item.ProductId);

//                if (cartFromDb == null)
//                {

//                    ShoppingCart cart = new ShoppingCart()
//                    {
//                        ProductId = item.ProductId,
//                        ApplicationUserId = userId,
//                        Count = item.Count
//                    };
//                    _unitofwork.ShoppingCart.Add(cart);
//                }
//                else
//                {

//                    cartFromDb.Count += item.Count;
//                }
//            }


//            _unitofwork.Save();


//            return RedirectToAction(nameof(Index));
//        }
//        public IActionResult summary(string selectedItems)
//        {
//            var claimsIdentitiy = (ClaimsIdentity)User.Identity;
//            var claims = claimsIdentitiy.FindFirst(ClaimTypes.NameIdentifier);
//            // ... (Baki code same rahega) ...

//            ShoppingCartVM.OrderHeader.OrderTotal = 0; // Initialize total

//            foreach (var list in ShoppingCartVM.ListCart)
//            {
//                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
//                ShoppingCartVM.OrderHeader.OrderTotal += (list.Count * list.Price);
//                // ... baki description logic ...
//            }

//            // --- DISCOUNT LOGIC START ---
//            // Saare items ki total quantity calculate karein
//            int totalQuantity = ShoppingCartVM.ListCart.Sum(u => u.Count);

//            if (totalQuantity >= 5)
//            {
//                double discount = ShoppingCartVM.OrderHeader.OrderTotal * 0.1; // 10% Discount
//                ShoppingCartVM.OrderHeader.OrderTotal -= discount;

//                // View pe dikhane ke liye
//                ViewBag.DiscountApplied = "10% Bulk Discount Applied!";
//            }
//            //var claimsIdentitiy = (ClaimsIdentity)User.Identity;
//            //    var claims = claimsIdentitiy.FindFirst(ClaimTypes.NameIdentifier);
//            //CHECK BOX
//            var selectIds = selectedItems?.Split(',').Select(int.Parse).ToList();

//            if (selectIds == null || !selectIds.Any())

//                return RedirectToAction("Index");

//            ShoppingCartVM = new ShoppingCartVM()
//            {
//                ListCart = _unitofwork.ShoppingCart.GetAll(s => s.ApplicationUserId == claims.Value && selectIds.Contains(s.Id), includeProperties: "Product"),
//                OrderHeader = new OrderHeader()
//            };
//            //**
//            //**Select Adreess
//            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
//            var addresslist = _unitofwork.OrderHeader.GetAll(al => al.ApplicatonUserId == userId).ToList();
//            ViewBag.Addresslist = addresslist;
//            //***
//            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
//            foreach (var list in ShoppingCartVM.ListCart)
//            {
//                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
//                if (list.Product.Description.Length > 100)
//                {
//                    list.Product.Description = list.Product.Description.Substring(0, 99) + "...";
//                }
//            }
//            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
//            ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddress;
//            ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
//            ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
//            ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;
//            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;
//            return View(ShoppingCartVM);
//        }


// [HttpPost]
//        public IActionResult SaveAddress(OrderHeader orderHeader)
//        {
//            orderHeader.ApplicatonUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value;
//            _unitofwork.OrderHeader.Add(orderHeader);
//            _unitofwork.Save();
//            return RedirectToAction("summary");
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [ActionName("summary")]
//        public IActionResult summaryPost(string stripeToken, string selectedItems)
//        {
//            var claimsIdentity = (ClaimsIdentity)User.Identity;
//            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

//            if (claims == null) return NotFound();

//            var selectIds = selectedItems?.Split(',').Select(id => int.Parse(id.Trim())).ToList();

//            if (selectIds == null || !selectIds.Any())
//            {
//                TempData["Error"] = "No items selected for checkout.";
//                return RedirectToAction("Index");
//            }

//            // Sirf wahi items fetch karein jo select kiye gaye hain
//            ShoppingCartVM.ListCart = _unitofwork.ShoppingCart.GetAll(
//                sc => sc.ApplicationUserId == claims.Value && selectIds.Contains(sc.Id),
//                includeProperties: "Product"
//            );

//            ShoppingCartVM.OrderHeader.ApplicationUser = _unitofwork.ApplicationUser.FirstOrDefault(au => au.Id == claims.Value);
//            ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusPending;
//            ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
//            ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
//            ShoppingCartVM.OrderHeader.ApplicatonUserId = claims.Value;
//            ShoppingCartVM.OrderHeader.OrderTotal = 0; // Initialize total

//            // Pehle OrderHeader save karte hain taaki ID generate ho jaye
//            _unitofwork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
//            _unitofwork.Save();

//            int totalQuantityInOrder = 0;

//            foreach (var list in ShoppingCartVM.ListCart)
//            {
//                list.Price = SD.GetPriceBasedOnQuantity(list.Count, list.Product.Price, list.Product.Price50, list.Product.Price100);
//                ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);
//                totalQuantityInOrder += list.Count; // Quantity count kar rahe hain

//                OrderDetail orderDetail = new OrderDetail()
//                {
//                    ProductId = list.ProductId,
//                    OrderHeaderId = ShoppingCartVM.OrderHeader.Id,
//                    Price = list.Price,
//                    Count = list.Count,
//                };
//                _unitofwork.OrderDetail.Add(orderDetail);
//            }

//            // --- DISCOUNT LOGIC: 5 ya usse zyada items par 10% off ---
//            if (totalQuantityInOrder >= 5)
//            {
//                double discountAmount = ShoppingCartVM.OrderHeader.OrderTotal * 0.1;
//                ShoppingCartVM.OrderHeader.OrderTotal -= discountAmount;
//            }

//            // Update total in database after discount
//            _unitofwork.OrderHeader.Update(ShoppingCartVM.OrderHeader);
//            _unitofwork.Save();

//            // Selected items ko cart se remove karein
//            _unitofwork.ShoppingCart.RemoveRange(ShoppingCartVM.ListCart);
//            _unitofwork.Save();

//            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, 0);

//            // Stripe Payment Logic
//            if (stripeToken == null)
//            {
//                ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusDelayPayment;
//                ShoppingCartVM.OrderHeader.PaymentDueDate = DateTime.Now.AddDays(30);
//                ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
//            }
//            else
//            {
//                var options = new ChargeCreateOptions()
//                {
//                    // Stripe amount hamesha cents (int) mein leta hai isliye * 100
//                    Amount = Convert.ToInt32(ShoppingCartVM.OrderHeader.OrderTotal * 100),
//                    Currency = "usd",
//                    Description = "Order Id:" + ShoppingCartVM.OrderHeader.Id,
//                    Source = stripeToken
//                };

//                var service = new ChargeService();
//                Charge charge = service.Create(options);

//                if (charge.BalanceTransactionId == null)
//                {
//                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusRejected;
//                }
//                else
//                {
//                    ShoppingCartVM.OrderHeader.TransactionId = charge.BalanceTransactionId;
//                    if (charge.Status.ToLower() == "succeeded")
//                    {
//                        ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
//                        ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusApproved;
//                        ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
//                    }
//                }
//            }

//            _unitofwork.Save();
//            return RedirectToAction("OrderConfirmation", "Cart", new { id = ShoppingCartVM.OrderHeader.Id });
//        }


//        public async Task<IActionResult> OrderConfirmation(int id,int orderId) 
//        {
//            // 1️⃣ Get OrderHeader ONCE
//            var orderheader = _unitofwork.OrderHeader.FirstOrDefault(
//                o => o.Id == id,
//                includeProperties: "ApplicationUser"
//            );

//            if (orderheader == null)
//            {
//                return NotFound("Order Not Found");
//            }

//            // 2️⃣ Update Order Status
//            orderheader.Name = orderheader.ApplicationUser?.Name ?? "Customer";
//            orderheader.OrderStatus = SD.OrderStatusApproved;
//            orderheader.PaymentStatus = SD.PaymentStatusApproved;

//            _unitofwork.OrderHeader.Update(orderheader);
//            _unitofwork.Save();

//            // 3️⃣ Send Email
//            if (!string.IsNullOrEmpty(orderheader.ApplicationUser?.Email))
//            {
//                string subject = "Order Confirmation - Your Order is Successfully Placed";
//                string body = $@"
//            <h2>Thank You for Your Order!</h2>
//            <p>Order ID: <b>{orderheader.Id}</b></p>
//            <p>Your Name: <b>{orderheader.Name}</b></p>
//            <p>Order Date: <b>{orderheader.OrderDate}</b></p>
//            <p>Total Amount: ₹ {orderheader.OrderTotal}</p>
//            <p>Your order is placed.</p>";

//                await _emailSender.SendEmailAsync(
//                    orderheader.ApplicationUser.Email,
//                    subject,
//                    body
//                );
//            }


//            var orderHeader = _unitofwork.OrderHeader.FirstOrDefault(
//                u => u.Id == id,
//                includeProperties: "ApplicationUser"
//            );


//            if (orderHeader == null) return NotFound();

//            string customerNumber = orderHeader.PhoneNumber;
//            if (!customerNumber.StartsWith("+"))
//            {
//                customerNumber = "+91" + customerNumber;
//            }

//            // 4. Call the service
//            if (!string.IsNullOrEmpty(customerNumber))
//            {
//                await _smsService.SendOrderConfirmationAsync(customerNumber, orderHeader.Id.ToString());
//            }
//          /*  if (orderHeader.ApplicationUser?.Email != null)
//            {
//                await _smsService.SendEmailAsync(orderHeader.ApplicationUser.Email, orderHeader.Id.ToString());
//            }*/
//            await _smsService.MakeOrderConfirmationCallAsync(customerNumber, orderHeader.Id.ToString());

//            return View(orderHeader);
//        }

//    }
//}

