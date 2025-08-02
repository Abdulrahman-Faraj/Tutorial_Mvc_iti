using System.Runtime.Intrinsics.Arm;
using Assigment_Day2_iti.Models;
using Assigment_Day2_iti.Repository;
using Assigment_Day2_iti.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigment_Day2_iti.Controllers
{
    public class InstructoreController : Controller
    {
      
        //IinstructoreRepository _instRepo;
        //IDepartmentRepository _deptRepo;
        //ICourseRepo _courseRepo;
        IGenericRepo<Instructore> _instRepo;
        IGenericRepo<Department> _deptRepo;
        IGenericRepo<Course> _courseRepo;


        public InstructoreController(
            IGenericRepo<Instructore> instRepo, IGenericRepo<Department> deptRepo, IGenericRepo<Course> courseRepo)
        {
            _instRepo = instRepo;
            _deptRepo = deptRepo;
            _courseRepo = courseRepo;
        }
        public IActionResult Index()
        {
            var instlist = _instRepo.GetAll();

            return View("Index", instlist);
        }
        public IActionResult Details(int id)
        {
            //var inst = _instRepo.GetInstructoreIncludeDepratmentIncludeCourse(id);
            var instructore = _instRepo._GetEntityWithInclude(id, "Department", "Course");
            return View("Details",instructore);
        }
        public IActionResult Add()
        {
            InstructorewithDepartmentAndCourseList i = new InstructorewithDepartmentAndCourseList();
            i.Departments = _deptRepo.GetAll();
            i.Courses = _courseRepo.GetAll();  

            return View("Add",i);
        }
        public IActionResult SaveAdd(InstructorewithDepartmentAndCourseList instructore)
        {
            if (instructore.Name != null)
            {

                Instructore Newinstructore = new Instructore();
                Newinstructore.Name = instructore.Name;
                Newinstructore.Address = instructore.Address;
                Newinstructore.ImageUrl = instructore.ImageUrl;
                Newinstructore.Salary = instructore.Salary;
                Newinstructore.Dept_Id = instructore.Dept_Id;
                Newinstructore.Crs_Id = instructore.Crs_Id;
                
                _instRepo.Add(Newinstructore);
                _instRepo.Save();
                return RedirectToAction("Index");
            }
            instructore.Departments = _deptRepo.GetAll();
            instructore.Courses = _courseRepo.GetAll();
            return View("Add",instructore);

        }
        public IActionResult Delete(int id)
        {
          _instRepo.Delete(id);
            _instRepo.Save();
            return RedirectToAction("Index");
        }
        public IActionResult Search()
        {
            return View("Search");
        }
        //public IActionResult SearchOk(string Name)
        //{
        //    var list = _instRepo.GetInstructoreIncludeDepratmentIncludeCourseWithWhere(Name);
        //    return View("SearchOk", list);
        //}
    }
}
