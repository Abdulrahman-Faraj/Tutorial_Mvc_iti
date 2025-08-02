using Assigmnet_Mvc_iti.Models;

namespace Assigmnet_Mvc_iti.Repository
{
    public interface IDepartmentRepository
    {
        public string id { get; set; }
        public void Add(Department obj);
        public void Update(Department obj);
        public void Delete(int id);
        public List<Department> GetAll();
        public Department GetById(int id);
        public void Save();
    }
}
