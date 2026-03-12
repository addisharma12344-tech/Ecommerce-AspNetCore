using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_112.Models
{
    public class CoverType
    {
        public int Id{ get; set; }
        [Required]
        public String  Name { get; set; }
    }
}
