using Ecomm_project_112.DataAccess.Data;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models.ViewModels;
using Ecomm_Project_112.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_Project_112.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]
    public class OrderController : Controller
    {
        private readonly IOrderHeaderRepository _orderHeaderRepo;
        private readonly ApplicationDbContext _context;

        public OrderController(IOrderHeaderRepository orderHeaderRepo
            )
        {
            _orderHeaderRepo = orderHeaderRepo;
        }
        public async Task<IActionResult> List()
        {
            var orderHeaders = await _orderHeaderRepo.GetAllAsync(includeProperties: "ApplicationUser");

            return View(orderHeaders);
        }
        public IActionResult Details(int id)
        {
            var orderHeader = _orderHeaderRepo.GetFirstOrDefaultWithDetails(id);

            if (orderHeader == null)
            {
                return NotFound();
            }
            return View(orderHeader);
        }


        public async Task<IActionResult> Dashboard()
        {

            var orders = await _orderHeaderRepo
                .GetAllAsync(includeProperties: "ApplicationUser,OrderDetails.Product");

            // Month Wise
            var monthWise = orders
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new MonthWiseVM
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalOrders = g.Count(),
                    TotalSale = g.Sum(x => x.OrderTotal)
                })
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .Take(5)
                .ToList();

            // Customer Wise
            var customerWise = orders
                .GroupBy(o => o.ApplicationUser.Name)
                .Select(g => new CustomerWise
                {
                    CustomerName = g.Key,
                    TotalOrders = g.Count(),
                    TotalAmount = g.Sum(x => x.OrderTotal)
                })
                .OrderByDescending(x => x.TotalOrders)
                .Take(5)
                .ToList();

            // Location Wise
            var locationWise = orders
                .GroupBy(o => o.ApplicationUser.State)
                .Select(g => new LocationWiseVM
                {
                    State = g.Key,
                    TotalOrders = g.Count()
                })
                .OrderByDescending(x => x.TotalOrders)
                .Take(5)
                .ToList();

            // Product Wise
            var productWise = orders
                .SelectMany(o => o.OrderDetails)
                .GroupBy(d => d.OrderHeader.Name)
                .Select(g => new ProductWiseVM
                {
                    ProductName = g.Key,
                    TotalCount = g.Sum(x => x.Count)
                })
                .OrderByDescending(x => x.TotalCount)
                .Take(5)
                .ToList();

            var vm = new DashboardVM
            {
                MonthWise = monthWise,
              
                LocationWise = locationWise,
                ProductWise = productWise
            };

            return View(vm);
        }
    }
}