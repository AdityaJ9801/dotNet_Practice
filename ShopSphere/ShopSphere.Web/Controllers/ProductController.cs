using Microsoft.AspNetCore.Mvc;
using ShopSphere.Web.Models;
using System.Collections.Generic;

namespace ShopSphere.Web.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop",
                    Price = 55000
                },
                new Product
                {
                    Id = 2,
                    Name = "Headphones",
                    Price = 2500
                }
            };

            return View(products);
        }
    }
}