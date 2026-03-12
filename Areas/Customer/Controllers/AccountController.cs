/*using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Mvc;



namespace Ecomm_Project_112.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AccountController : Controller
    {

        private readonly NotificationService _notificationService;
        // Database context bhi inject karein agar DB check karna hai

        public AccountController(NotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET: Login Page
        public IActionResult Login()
        {
            return View();
        }
        // POST: Step 1 - Check Password & Send OTP
        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // 1. Database se check karein ki Admin ID/Pass sahi hai ya nahi
            // Example: if (username == "admin" && password == "admin123")

          *//*  bool isValidAdmin = username == "admin" && password == "12345"*//*; // Dummy check

            if (ModelState.IsValid)
            {
                // 2. Random 4 digit OTP generate karein
                Random generator = new Random();
                string otp = generator.Next(1000, 9999).ToString();

                // 3. OTP ko Session mein save karein (Temporary)
                HttpContext.Session.SetString("CurrentOTP", otp);
                HttpContext.Session.SetString("AdminUser", username); // Username bhi yaad rakhein

                // 4. Admin ke phone par SMS bhejein (Number DB se lein)
                string adminPhone = "‪+1 989 342 3053‬";
                _notificationService.SendLoginOTP(adminPhone, otp);

                // 5. Verify OTP wale page par bhej dein
                return RedirectToAction("VerifyOtp");
            }
            else
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }
         
        }
   

   // GET: OTP Page dikhana
   public IActionResult VerifyOtp()
        {
            return View();
        }

        // POST: Step 2 - Verify OTP & Final Login
        [HttpPost]
        public IActionResult VerifyOtp(string enteredOtp)
        {
            // Session se original OTP nikalein
            var originalOtp = HttpContext.Session.GetString("CurrentOTP");

            if (originalOtp != null && enteredOtp == originalOtp)
            {
                // --- SUCCESS ---

                // 1. Session clear karein (Security)
                HttpContext.Session.Remove("CurrentOTP");

                // 2. Yahan actually User ko Login karwayein (Cookie Auth)
                // Example:
                // var claims = new List<Claim> { new Claim(ClaimTypes.Name, "Admin") };
                // var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                // HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(identity));

                return RedirectToAction("Index", "AdminDashboard"); // Admin Panel par bhejein
            }
            else
            {
                ViewBag.Error = "Galat OTP! Kripya dobara try karein.";
                return View();
            }
        }

    }
}
    
*/