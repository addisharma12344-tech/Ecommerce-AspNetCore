using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_112.Models.ViewModels
{
    public class DashboardVM
    {
        //public List<MonthWiseVM> MonthWise { get; set; }
        //public List<CustomerWiseVM> CustomerWise { get; set; }
        //public List<LocationWiseVM> LocationWise { get; set; }
        //public List<ProductWiseVM> ProductWise { get; set; }
        public List<MonthWiseVM> MonthWise { get; set; } = new List<MonthWiseVM>();
        public List<CustomerWiseVM> CustomerWise { get; set; } = new List<CustomerWiseVM>();
        public List<LocationWiseVM> LocationWise { get; set; } = new List<LocationWiseVM>();
        public List<ProductWiseVM> ProductWise { get; set; } = new List<ProductWiseVM>();
    }
}
