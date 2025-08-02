using Assigmnet_Mvc_iti.Data;
using Assigmnet_Mvc_iti.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assigmnet_Mvc_iti.Controllers
{
    public class ProductController : Controller
    {
        //private readonly ProductBL productBL;
        public IActionResult Index()
        {
            return View();
        }

        //public IActionResult Add(Product product)
        //{
        //    productBL.Add(product);
        //    return View("AddProduct");
        //}
        public IActionResult GetAll()
        {
            ProductBL productBL = new ProductBL();
            var listProducts = productBL.GetAll();
            return View("GetAllProducts", listProducts);
        }
        public IActionResult GetById(int id)
        {
            ProductBL productBL = new ProductBL();

            var product = productBL.GetById(id);
            return View("GetProduct", product);
        }
    }
}
