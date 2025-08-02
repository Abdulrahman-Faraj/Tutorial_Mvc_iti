using Assigmnet_Mvc_iti.Models;

namespace Assigmnet_Mvc_iti.Repository
{
    public interface IEmployeeRepository : IGenericRepo<Employee>
    {
        //public new void Add(Employee obj);
        //public new void Update(Employee obj);
        //public new void Delete(int id);
        //public new List<Employee> GetAll();

        //public new Employee GetById(int id);
        public List<Employee> GeteEmployeesByDepartmentId(int id);
        //public new void Save();
    }
}
