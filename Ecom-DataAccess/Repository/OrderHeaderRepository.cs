using Ecomm_project_112.DataAccess.Data;
using Ecomm_project_112.DataAccess.Repository.IRepository;
using Ecomm_Project_112.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_project_112.DataAccess.Repository
{
    public class OrderHeaderRepository:Repository<OrderHeader>,IOrderHeaderRepository
    {
        private readonly ApplicationDbContext _context;
        public OrderHeaderRepository(ApplicationDbContext context):base(context) 

        {
                _context = context;
        }

        public OrderHeader GetFirstOrDefaultWithDetails(int id)
        {
            return _context.OrderHeaders
                            .Include(oh => oh.ApplicationUser)
                            .Include(oh => oh.OrderDetails)
                            .ThenInclude(od => od.Product)
                            .FirstOrDefault(oh => oh.Id == id);
        }
    }
}
