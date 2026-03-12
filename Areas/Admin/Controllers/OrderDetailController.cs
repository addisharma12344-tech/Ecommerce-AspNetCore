using Ecomm_project_112.DataAccess.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize()]
    public class Orderdetail : Controller
    {
        private readonly ApplicationDbContext _context;

        public Orderdetail(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> History()
         {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var userOrders = await _context.OrderHeaders
                .Where(o => o.ApplicatonUserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return View(userOrders);
        }
               public async Task<IActionResult> Details(int orderId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var orderHeader = await _context.OrderHeaders
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
                .Where(o => o.Id == orderId && o.ApplicatonUserId == userId)
                .FirstOrDefaultAsync();

            if (orderHeader == null)
            {
                return NotFound();
            }
            return View(orderHeader);
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
