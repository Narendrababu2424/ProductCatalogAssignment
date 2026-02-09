namespace ProductCatalogMVC_Assignment2.Business_Logic_class
{
    using ProductCatalogMVC_Assignment2.Models;

    public class ProductBL
    {
        private List<Product> products;

        public ProductBL()
        {
            products = new List<Product>()
            {
                new Product
                {
                    Id = 1,
                    ProductName = "iPhone 17 Pro Max",
                    ProductPrice = 999,
                    ImageUrl = "/images/iphone.jpg",
                    Description = "Latest Apple iPhone with A17 chip"
                },
                new Product
                {
                    Id = 2,
                    ProductName = "AirPods Pro",
                    ProductPrice = 249,
                    ImageUrl = "/images/airpods.jpg",
                    Description = "Noise cancelling wireless earbuds"
                },
                new Product
                {
                    Id = 3,
                    ProductName = "iPad",
                    ProductPrice = 599,
                    ImageUrl = "/images/ipad.jpg",
                    Description = "Powerful tablet for work and entertainment"
                },
                new Product
                {
                    Id = 4,
                    ProductName = "MacBook Air",
                    ProductPrice = 1299,
                    ImageUrl = "/images/macbook.jpg",
                    Description = "Lightweight laptop with M-series chip"
                },
                new Product
                {
                    Id = 5,
                    ProductName = "Apple Watch",
                    ProductPrice = 399,
                    ImageUrl = "/images/watch.jpg",
                    Description = "Smartwatch for fitness and health tracking"
                }
            };
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public Product GetProductById(int id)
        {
            return products.FirstOrDefault(p => p.Id == id);
        }
    }
}

