using Assigment_Day2_iti.Models;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Assigment_Day2_iti.Repository
{
    public class CourseRepo : ICourseRepo
    {
        AssContext _context;
        public CourseRepo(AssContext context)
        {
            _context = context;
        }
        public void Add(Course course)
        {
            _context.Add(course);
        }

        public void Delete(int id)
        {
            var course = GetById(id);   
            _context.Remove(course);
        }

        public List<Course> GetAll()
        {
            return _context.Course.ToList();
        }

        public Course GetById(int id)
        {
            return _context.Course.FirstOrDefault(c => c.Id == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Course course)
        {
            _context.Update(course);
        }
    }
}
