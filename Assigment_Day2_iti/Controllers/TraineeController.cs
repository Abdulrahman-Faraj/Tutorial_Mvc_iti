using Assigment_Day2_iti.Models;
using Assigment_Day2_iti.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigment_Day2_iti.Controllers
{
    public class TraineeController : Controller
    {
        AssContext _context = new AssContext();
        public IActionResult Index()
        {
            var trainees = _context.Trainee.AsNoTracking().ToList();
            return View("Index", trainees);
        }

        public IActionResult ShowResult(int traineeid, int crsid)
        {
            Course course = _context.Course.AsNoTracking().FirstOrDefault(c => c.Id == crsid);
            Trainee trainee = _context.Trainee.AsNoTracking().FirstOrDefault(t => t.Id == traineeid);
            crsResult crsResult = _context.CrsResults.AsNoTracking().FirstOrDefault(r => r.crs_id == crsid && r.trainee_id == traineeid);


            if (crsResult == null)
            {
                return RedirectToAction("Index");
            }

            bool check = crsResult.Degree >= course.MinDegree;
            string color = check ? "Green" : "Red";
            string passOrFail = check ? "Pass" : "Fail";



            ShowResultViewModel vm = new ShowResultViewModel
            {
                CourseName = course.Name,
                TraineeName = trainee.Name,
                TraineeDegree = crsResult.Degree,
                PassOrFail = passOrFail,
                Color = color

            };
            return View("ShowResult", vm);
        }
        public IActionResult ShowCourseResult(int id)
        {
            //var result = _context.Course.AsNoTracking()
            //    .Join(_context.CrsResults,
            //    course => course.Id,
            //    crsResult => crsResult.crs_id,
            //    (course, crsResult) => new { course, crsResult })
            //    .Join(_context.Trainee,
            //    Join1 => Join1.crsResult.trainee_id,
            //trinaee => trinaee.Id,
            //   (Join1, trinaee) => new { Join1, trinaee })
            //    .Where(t => t.Join1.course.Id == id)
            //    .GroupBy(t => new { t.Join1.course.Id, t.Join1.course.Name, t.Join1.course.MinDegree })
            //   .Select(g => new ShowCourseResultViewModel
            //   {
            //       CourseName = g.Key.Name,
            //       MinDegree = g.Key.MinDegree,
            //       CourseTrainee = g.Select(final => new CourseResultTrainee
            //       {

            //           TraineeName = final.trinaee.Name,
            //           TraineeDegree = final.Join1.crsResult.Degree,
            //           PassOrFail = final.Join1.crsResult.Degree >= final.Join1.course.MinDegree ? "Pass" : "Fail",
            //           color = final.Join1.crsResult.Degree >= final.Join1.course.MinDegree ? "Green" : "Red"
            //       }).ToList()

            //   }).FirstOrDefault();
            //////////////////////////////////////////////////////
            //var result2 = _context.Trainee.AsNoTracking()
            //    .Select(t => t.CrsResult.Where(t => t.crs_id == id)
            //    .Select(t => new
            //    {
            //        CourseName = t.Course.Name,
            //        TraineeName = t.Trainee.Name,
            //        minDegree = t.Course.MinDegree,
            //        Degree = t.Degree,
            //    }).Select(t => new ShowCourseResultViewModel)
            ////////////////////////////////////////////////////////
            var result3 = _context.Course.AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new ShowCourseResultViewModel
                {
                    CourseName = t.Name,
                    MinDegree = t.MinDegree,
                    CourseTrainee = t.CrsResult.Select(r => new CourseResultTrainee
                    {
                        TraineeName = r.Trainee.Name,
                        TraineeDegree = r.Degree,
                        PassOrFail = r.Degree >= t.MinDegree ? "Pass" : "Fail",
                        color = r.Degree >= t.MinDegree ? "Green" : "Red"

                    }).ToList()
                }).FirstOrDefault();
            //var course = _context.Course.FirstOrDefault(c =>c.Id == id);    
            //ShowCourseResultViewModel vm = new ShowCourseResultViewModel
            //{
            //    CourseName = course.Name,
            //    MinDegree = course.MinDegree,

            //};
            //var result4 = _context.CrsResults.AsNoTracking()
            //    .Where(c => c.crs_id == id)
            //    .Select(c => new ShowCourseResultViewModel
            //    {
            //        CourseName = c.Course.Name,
            //        MinDegree = c.Course.MinDegree,
            //        CourseTrainee = new List<CourseResultTrainee>
            //        {
            //            new CourseResultTrainee {
            //            TraineeName = c.Trainee.Name,
            //            TraineeDegree = c.Degree,
            //            PassOrFail = c.Degree >= c.Course.MinDegree ? "Pass" : "Fail",
            //            color = c.Degree >= c.Course.MinDegree ? "Green" : "Red",
            //            }
            //        }.ToList()
            //    }
            //        ).FirstOrDefault();
            if (result3 == null)
            {
                return RedirectToAction("Index","Course");
            }


            return View("ShowCourseResult", result3);
        }
        public IActionResult ShowTraineeResult(int id)
        {
            var trainee = _context.Trainee.AsNoTracking()
                .Where(t => t.Id == id)
                .Select(t => new ShowTraineeResultViewModel
                {
                    TraineeName = t.Name,
                    traineeResults = t.CrsResult.Select(c => new TraineeResult
                    {
                        CourseName = c.Course.Name,
                        TraineeDegree = c.Degree,
                        PassOrFail = c.Degree >= c.Course.MinDegree ? "Pass" : "Fail",
                        color = c.Degree >= c.Course.MinDegree ? "Green" : "Red",
                    }).ToList()
                }).FirstOrDefault();
            if (trainee == null) { return NotFound(); }
            return View("ShowTraineeResult",trainee);
        }

    }

}
