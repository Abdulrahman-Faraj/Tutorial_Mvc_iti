using Assigment_Day2_iti.Models;
using Microsoft.EntityFrameworkCore;

namespace Assigment_Day2_iti.Repository
{
    public class InstructoreRepository : IinstructoreRepository
    {
        AssContext _context;
        public InstructoreRepository(AssContext context)
        {
            _context = context;
        }
        public void Add(Instructore instructore)
        {
            _context.Add(instructore);
        }

        public void Delete(int id)
        {
            var inst = GetById(id);
            _context.Remove(inst);
        }

        public List<Instructore> GetAll()
        {
            return _context.Instructore.ToList();
        }

        public Instructore GetById(int id)
        {

            return _context.Instructore.FirstOrDefault(i => i.Id == id);
        }

        public Instructore GetInstructoreIncludeDepratmentIncludeCourse(int id)
        {

            return _context.Instructore.Include(d => d.Department).Include(c => c.Course).FirstOrDefault(i => i.Id == id);
        }
        public List<Instructore> GetInstructoreIncludeDepratmentIncludeCourseWithWhere(string name)
        {

            return _context.Instructore.Include(d => d.Department).Include(c => c.Course).Where(i => i.Name == name).ToList();
        }
        public Instructore GetInstructoreWithInclude(int id, string? entity1, string? entity2)
        {
            return _context.Instructore.Include(entity1).Include(entity2).FirstOrDefault(i => i.Id == id);
        }
        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Instructore instructore)
        {
            _context.Update(instructore);
        }
    }
}
