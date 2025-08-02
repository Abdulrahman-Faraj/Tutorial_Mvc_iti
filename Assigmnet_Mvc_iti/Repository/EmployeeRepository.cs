using Assigmnet_Mvc_iti.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigmnet_Mvc_iti.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        ITIContext context;
        public EmployeeRepository(ITIContext _context)
        {
            context = _context;
            
            //context = new ITIContext();
        }
        //crud
        public void Add(Employee obj)
        {
            context.Add(obj);
        }
        public void Update(Employee obj)
        {
            context.Update(obj);
        }
        public void Delete(int id)
        {
            Employee dept = GetById(id);
            context.Remove(dept);
        }
        public List<Employee> GetAll()
        {
            return context.Employee.ToList();
        }

        public Employee GetById(int id)
        {
            return context.Employee.FirstOrDefault(d => d.Id == id);
        }
        public void Save()
        {
            context.SaveChanges();
        }

        public List<Employee> GeteEmployeesByDepartmentId(int id)
        {
            return context.Employee.Where(d => d.DeptId == id).ToList();
        }
    }
}
