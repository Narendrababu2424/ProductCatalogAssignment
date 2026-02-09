using Microsoft.AspNetCore.Mvc;
using ProductCatalogMVC_Assignment2.Business_Logic_class;

namespace ProductCatalogMVC_Assignment2.Controllers
{
    public class ProductController : Controller
    {
        private readonly ProductBL _productBL = new ProductBL();

        public IActionResult ShowAll()
        {
            var products = _productBL.GetAllProducts();
            return View(products);
        }

        public IActionResult ShowById(int id)
        {
            var product = _productBL.GetProductById(id);

            if (product == null)
            {
                return NotFound("Product not found");
            }

            return View(product);
        }
    }
}
