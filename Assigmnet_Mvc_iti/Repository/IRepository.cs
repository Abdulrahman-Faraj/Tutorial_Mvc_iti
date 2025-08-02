namespace Assigmnet_Mvc_iti.Repository
{
    public interface IRepository<T>  
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(int id);
        List<T> GetAll();
        T GetById(int id);
    }
}
