using Assigment_Day2_iti.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;




namespace Assigment_Day2_iti.Controllers
{
    public class CourseController : Controller
    {
        AssContext context = new AssContext();
        public IActionResult Index(string sortorder , string Searchsort ,string currentfilter , int? page)
        {
            ViewBag.CurrentSort = sortorder;
            ViewBag.NameSortParm =
                String.IsNullOrEmpty(sortorder) ? "name_desc" :"";
            ViewBag.hourSortParm = sortorder == "hour" ? "hour_desc" : "hour";

            if (Searchsort != null)
            {
                page = 1;
            }
            else
            {
                Searchsort = currentfilter;
            }
            ViewBag.CurrentFilter = Searchsort;
            //var course = from s in context.Course
            //             select s;
            var course = context.Course.AsQueryable();
            if (!String.IsNullOrEmpty(Searchsort))
            {
                course = course.Where(c => c.Name.Contains(Searchsort));
            }
            switch (sortorder)
            {
                case "name_desc":
                    course = course.OrderByDescending(s => s.Name);
;                    break;

                case "hour":
                    course = course.OrderBy(s => s.Hours);
                    break;
                case "hour_desc":
                    course = course.OrderByDescending(s => s.Hours);
                    break;
                default:
                    course = course.OrderBy(s => s.Name);
                    break;

            }
            //var listofcourse = context.Course.ToList() ;

            int pagesize = 3;
            int pagenumber = (page ?? 1);


            return View("Index",course.ToList());
        }
        public IActionResult AddCourse()
        {
            Course course = new Course();
            //ViewBag.Department = context.Department.ToList();
            //ViewBag.Instructore = context.Instructore.ToList();
            return View("SaveCourse",course);
        }
        public IActionResult SaveCourse(Course course)
        {
            //if (ModelState.IsValid)
            //{
            //    course.Instructore = ViewBag.Instructore;
            //    context.Course.Add(course);
            //    context.SaveChanges();
            //    return RedirectToAction("Index");
            //}
            //else
            //{

            //    ViewBag.Department = context.Department.ToList();
            //    ViewBag.Instructore = context.Instructore.ToList();
            //    return View("SaveCourse", course);
            //}
            if (course.DeptId != 0)
            {
                course.Instructore = ViewBag.Instructore;
                context.Course.Add(course);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("DeptId", "Select Department");
                ViewBag.Department = context.Department.ToList();
                ViewBag.Instructore = context.Instructore.ToList();
                return View("SaveCourse", course);

            }
        }
        //Remote attrubite using ajax call
        public IActionResult CheckName(string Name,int Hours)
        {
            if (Name.Contains("ITI") && Hours == 20)
            {
                return Json(true);
            }
            return Json(false);

        }
        public IActionResult Details(int id)
        {
            var course = context.Course.Include(d => d.Department).FirstOrDefault(c => c.Id == id);
            return View("Details", course);
        }
    }
}
