using Assigmnet_Mvc_iti.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigmnet_Mvc_iti.Repository
{
    public class GenericRepo<T> : IGenericRepo<T> where T : class
    {
        private readonly ITIContext _context;
        private readonly DbSet<T> table;
        private readonly string _id;
        public GenericRepo(ITIContext context)
        {
            _context = context;
            table = _context.Set<T>();
            _id = Guid.NewGuid().ToString();
        }

        public string GetGuid()
        {
            return _id;
        }
        public void Add(T obj)
        {
            table.Add(obj);
        }

        public void Delete(int id)
        {
            var entity = GetById(id);
            table.Remove(entity);
        }

        public List<T> GetAll()
        {
            return table.ToList();
        }
        public T GetById(int id)
        {
            return table.Find(id);
        }

        //public T GetEntityWithInclude(int id, string entity1, string entity2)
        //{
        //    return table.Include(entity1).Include(entity2).FirstOrDefault(t => EF.Property<int>(t, "id") == id);
        //}
        //public T _GetEntityWithInclude(int id, params string[] Includes)
        //{
        //    IQueryable<T> query = table;
        //    foreach (var Include in Includes)
        //    {
        //        query = query.Include(Include);
        //    }
        //    return query.FirstOrDefault(e => EF.Property<int>(e, "id") == id);
        //}

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(T obj)
        {
            table.Update(obj);
        }


    }
}
