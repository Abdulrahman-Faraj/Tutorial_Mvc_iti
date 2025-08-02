using Assigmnet_Mvc_iti.Data.Repo;
using Assigmnet_Mvc_iti.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigmnet_Mvc_iti.Data
{
    public class ProductBL : IProduct
    {
        //private readonly AssitiContext _context;

        public ProductBL()
        {
            //_context = context;
        }
        //public bool Add(Product product)
        //{
        //    if (product == null)
        //    {
        //        return false;  
        //    }
        //    _context.Products.Add(product);
        //   var status = _context.SaveChanges();

        //    if (status == 200) return true;
        //    {
        //        return false;
        //    }
        //}

        //public bool DeleteAll(int id)
        //{
        //    _context.Products.ExecuteDelete();
        //    return true;

        //}

        //public bool DeleteById(int id)
        //{
        //    _context.Products.Where(p => p.id == id);
        //    return true;
        //}

        public List<Product> GetAll()
        {
            return Products.ToList();
            
        }

        public Product GetById(int id)
        {
           return Products.FirstOrDefault(p=> p.id == id);
        }

        public List<Product> Products = new List<Product>()
        {
            new Product{id =1 ,ProductName ="p1" , Description ="test" ,Price  =10},
            new Product{id = 2,ProductName ="p2" , Description ="test" ,Price  =20},
            new Product{id = 3,ProductName = "p3", Description = "test",Price  =30},
            new Product{id = 4,ProductName = "p4", Description = "test",Price  =40},
            new Product{id = 5,ProductName = "p5", Description ="test" ,Price  =55},
            new Product{id = 6,ProductName = "p6", Description ="test" ,Price  =68},
            new Product{id = 7,ProductName = "p7", Description = "test",Price  =150},

        };
    }
}
