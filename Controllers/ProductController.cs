using ProductCatalogApplication.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ProductCatalogApplication.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        /// <summary>
        /// Product List View   
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            List<Product> products = new List<Product>();

            products.Add(new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Description = "Dell Laptop",
                Price = 55000,
                Category = "Electronics"
            });

            products.Add(new Product
            {
                ProductId = 2,
                ProductName = "Mobile",
                Description = "Samsung Mobile",
                Price = 25000,
                Category = "Electronics"
            });

            products.Add(new Product
            {
                ProductId = 3,
                ProductName = "Headphones",
                Description = "Wireless Headphones",
                Price = 3000,
                Category = "Accessories"
            });

            return View(products);
        }
        /// <summary>
        /// Product Details view 
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ActionResult Details(int id)
        {
            Product product = null;

            if (id == 1)
            {
                product = new Product
                {
                    ProductId = 1,
                    ProductName = "Laptop",
                    Description = "Dell Laptop",
                    Price = 55000,
                    Category = "Electronics"
                };
            }
            else if (id == 2)
            {
                product = new Product
                {
                    ProductId = 2,
                    ProductName = "Mobile",
                    Description = "Samsung Mobile",
                    Price = 25000,
                    Category = "Electronics"
                };
            }
            else if (id == 3)
            {
                product = new Product
                {
                    ProductId = 3,
                    ProductName = "Headphones",
                    Description = "Wireless Headphones",
                    Price = 3000,
                    Category = "Accessories"
                };
            }

            return View(product);
        }
    }
}