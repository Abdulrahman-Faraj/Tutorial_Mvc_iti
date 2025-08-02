namespace Assigmnet_Mvc_iti.Repository
{
    public interface IGenericRepo<T> where T : class
    {
        void Add(T obj);
        void Update(T obj);
        void Delete(int id);
        List<T> GetAll();
        T GetById(int id);
        void Save();
        //string GetGuid();
        //T GetEntityWithInclude(int id, string entity1, string entity2);
        //T _GetEntityWithInclude(int id, params string[] include);
    }
}
