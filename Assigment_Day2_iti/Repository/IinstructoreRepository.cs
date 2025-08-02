using Assigment_Day2_iti.Models;

namespace Assigment_Day2_iti.Repository
{
    public interface IinstructoreRepository
    {
        void Add(Instructore instructore);
        void Update(Instructore instructore);
        void Delete(int id);
        List<Instructore> GetAll();
        Instructore GetById(int id);
        Instructore GetInstructoreIncludeDepratmentIncludeCourse(int id);
        List<Instructore> GetInstructoreIncludeDepratmentIncludeCourseWithWhere(string name);
        Instructore GetInstructoreWithInclude(int id, string entity1, string entity2);

        void Save();
    }
}
