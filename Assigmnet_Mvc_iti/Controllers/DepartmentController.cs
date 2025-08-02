using Assigmnet_Mvc_iti.Models;
using Assigmnet_Mvc_iti.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assigmnet_Mvc_iti.Controllers
{
    public class DepartmentController : Controller
    {
        
        
        IGenericRepo<Department> _DepartmentRepository;
        IEmployeeRepository _EmployeeRepository;


        public DepartmentController(IGenericRepo<Department> departmentRepository, IEmployeeRepository EmployeeRepository)
        {
            _DepartmentRepository = departmentRepository;
            _EmployeeRepository = EmployeeRepository;

        }
        //public string testDI()
        //{
        //    return $"{_DepartmentRepository.GetGuid()}";
        //}
        public IActionResult DeptEmps()
        {
            return View("DeptEmps",_DepartmentRepository.GetAll());
        }

        public IActionResult GetEmpsByDeptId(int id)
        {
            List<Employee> employees = _EmployeeRepository.GeteEmployeesByDepartmentId(id);
            return Json(employees);
        }
        //IDepartmentRepository _DepartmentRepository;
        [Authorize]
        public IActionResult Index()
        {
            var depts = _DepartmentRepository.GetAll();

            return View("Index", depts); 
            //return PartialView("Index", depts);
        }
        [HttpGet]
        public IActionResult Add()
        {
            return View("Add");
        }

        [HttpPost]
        public IActionResult SaveAdd(Department newDeptfromRequest)
        {
            //if (Request.Method == "Post")
            //{
                
            //}

            if (newDeptfromRequest.Name != null)
            {
                _DepartmentRepository.Add(newDeptfromRequest);
                _DepartmentRepository.Save();
                //var depts = context.Department.ToList();
                //return View("Index",depts);
                return RedirectToAction("Index");
            }
            return View("Add", newDeptfromRequest);
        }

    }
}
