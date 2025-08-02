using Assigment_Day2_iti.Models;

namespace Assigment_Day2_iti.Repository
{
    public interface IDepartmentRepository
    {
        void Add(Department department);
        void Update(Department department);
        void Delete(int id);
        List<Department> GetAll();
        Department GetById(int id);
        void Save();
    }
}
