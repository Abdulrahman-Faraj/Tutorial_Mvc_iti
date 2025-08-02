using Assigment_Day2_iti.Models;

namespace Assigment_Day2_iti.Repository
{
    public class DepartmentRepository : IDepartmentRepository
    {
        AssContext _context;
        public DepartmentRepository(AssContext context)
        {
            _context = context;
        }
        public void Add(Department department)
        {
            _context.Add(department);
        }

        public void Delete(int id)
        {
            var dept = GetById(id);
            if (dept != null)
            {
                _context.Remove(dept);
            }
        }
        public List<Department> GetAll()
        {
            return _context.Department.ToList();
        }

        public Department GetById(int id)
        {
            return _context.Department.FirstOrDefault(d => d.Id == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Department department)
        {
            _context.Update(department);    
        }
    }
}
