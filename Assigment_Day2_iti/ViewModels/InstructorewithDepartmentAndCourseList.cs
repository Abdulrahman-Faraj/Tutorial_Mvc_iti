using Assigment_Day2_iti.Models;

namespace Assigment_Day2_iti.ViewModels
{
    public class InstructorewithDepartmentAndCourseList
    {
       
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }
        public int Crs_Id { get; set; }
        public int Dept_Id { get; set; }
        public List<Department> Departments { get; set; }  
        public List<Course> Courses { get; set; }
    }
}
