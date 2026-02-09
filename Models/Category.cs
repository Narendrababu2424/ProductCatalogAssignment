using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductCatalogMVC_Assignment2.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;

        public List<Product> Products { get; set; } = new List<Product>();
    }
}
