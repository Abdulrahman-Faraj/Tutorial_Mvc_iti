using Assigment_Day2_iti.Models;

namespace Assigment_Day2_iti.Repository
{
    public interface ICourseRepo
    {

        void Add(Course department);
        void Update(Course department);
        void Delete(int id);
        List<Course> GetAll();
        Course GetById(int id);
        void Save();

    }
}
