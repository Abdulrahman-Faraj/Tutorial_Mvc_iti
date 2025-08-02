using Assigmnet_Mvc_iti.Models;

namespace Assigmnet_Mvc_iti.Data.Repo
{
    public interface IProduct
    {
        public List<Product> GetAll();
        public Product GetById(int id);
        //public bool DeleteById(int id);
        //public bool DeleteAll(int id);

        //public bool Add(Product product);
    }
}
