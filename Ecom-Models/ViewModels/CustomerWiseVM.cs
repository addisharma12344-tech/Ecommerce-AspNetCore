using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_112.Models.ViewModels
{
    public class CustomerWiseVM
    {
        public List<MonthWiseVM> MonthWise { get; set; }
        public List<CustomerWiseVM> CustomerWise { get; set; }
        public List<LocationWiseVM> LocationWise { get; set; }
        public List<ProductWiseVM> ProductWise { get; set; }
        public string CustomerName { get; set; }
        public int TotalOrders { get; set; }
    }

    public class LocationWiseVM
    {
        public string State { get; set; }
        public int TotalOrders { get; set; }
    }

    public class ProductWiseVM
    {
        public string ProductName { get; set; }
        public int TotalCount { get; set; }
        public string CustomerName { get; set; }
        public int TotalOrders { get; set; }
    }
    public class CustomerWise
    {
        public string CustomerName { get; set; }
        public int TotalOrders { get; set; }
        public double TotalAmount { get; set; }
    }

}
