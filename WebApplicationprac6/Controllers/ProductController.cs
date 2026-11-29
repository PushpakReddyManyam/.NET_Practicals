using System.Collections.Generic;
using System.Web.Mvc;
using WebApplicationprac6.Models;

namespace WebApplicationprac6.Controllers
{
    public class ProductController : Controller
    {
        public ActionResult Index()
        {
            List<Product> products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 50000,
                    Category = "Electronics",
                    ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853?w=400"
                },

                new Product
                {
                    Id = 2,
                    Name = "Mobile",
                    Price = 25000,
                    Category = "Electronics",
                    ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=400"
                },

                new Product
                {
                    Id = 3,
                    Name = "Shoes",
                    Price = 2000,
                    Category = "Fashion",
                    ImageUrl = "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400"
                }
            };

            return View(products);
        }
    }
}