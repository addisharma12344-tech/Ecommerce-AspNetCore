using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_112.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string  Title { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Author { get; set; }
        [Required]
        public string ISBN { get; set; }
        [NotMapped]
        public int SoldCount { get; set; }
        [Required]
        [Range(1,1000)]
        public Double ListPrice { get; set; }        //600
        [Required]
        [Range(1, 1000)]
        public Double Price { get; set; }         //550
        [Required]
        [Range(1, 1000)]
        public Double Price50 { get; set; }     //500
        [Required]
        [Range(1, 1000)]
        public Double Price100 { get; set; }  //450
        [Display(Name ="Image Url")]
        public String ImageUrl { get; set; }
        [Display(Name ="Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        [Display(Name ="CoverType")]
        public int CoverTypeId { get; set; }
        public CoverType CoverType { get; set; }
    }
}
