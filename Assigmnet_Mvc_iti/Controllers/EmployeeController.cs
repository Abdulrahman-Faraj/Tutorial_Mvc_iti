using Assigmnet_Mvc_iti.Models;
using Assigmnet_Mvc_iti.Repository;
using Assigmnet_Mvc_iti.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assigmnet_Mvc_iti.Controllers
{
    public class EmployeeController : Controller
    {
        

        IGenericRepo<Employee> EmployeeRepository;
        IGenericRepo<Department> DepartmentRepository;

        public EmployeeController(IGenericRepo<Employee> employeeRepository, IGenericRepo<Department> departmentRepository) //inject
        {
            EmployeeRepository = employeeRepository;
            DepartmentRepository = departmentRepository;
        }
        //public string testDI()
        //{
        //    return $"{EmployeeRepository.GetGuid()}/////{DepartmentRepository.GetGuid()}";
        //}
        public IActionResult _EmpCardPartialView(int id)
        {
            return PartialView("_EmpCard", EmployeeRepository.GetById(id));
        }

        //ITIContext context = new ITIContext();
        //IEmployeeRepository EmployeeRepository;
        ////IRepository<T> repository;
        //IDepartmentRepository _DepartmentRepository;
        public IActionResult Index()
        {
            var emolist = EmployeeRepository.GetAll();
            return View("Index", emolist);
        }
        public IActionResult New()
        {
            ViewData["DepartmentList"] = EmployeeRepository.GetAll();
            return View("New");
        }
        [HttpPost]
        public IActionResult SaveNew(Employee EmpForRequest)
        {
            if (EmpForRequest.Name != null && ModelState.IsValid)
            {
                EmployeeRepository.Add(EmpForRequest);
                EmployeeRepository.Save();
                return RedirectToAction("Index");
            }
            ViewData["DepartmentList"] = DepartmentRepository.GetAll();
            return View("New", EmpForRequest);
            
        }
        public IActionResult Details(int id)
        {
            string msg = "Hello From Action"; // inform 1
            int temp = 50; // inform 2
            List<string> bracnches = new List<string>(); //inform 3
            bracnches.Add("Assuit");
            bracnches.Add("alex");
            bracnches.Add("cairo");
            var emp = EmployeeRepository.GetById(id);
            //additional info send to view from action
            ViewData["Msg"] = msg;
            ViewData["Temp"] = temp;
            ViewData["Brch"] = bracnches;
            ViewData.Model = emp;
            ViewBag.Color = "Red";
            ViewBag.Test = "test";
            return View("Details");
        }
        public IActionResult DetailsVM(int id)
        {

            var empModel = EmployeeRepository.GetById(id); ; //context.Employee.Include(d=>d.Department) .FirstOrDefault(e => e.Id == id);

            List<string> bracnches = new List<string>(); //inform 3
            bracnches.Add("Assuit");
            bracnches.Add("alex");
            bracnches.Add("cairo");

            EmpColorTempBrchMsgViewModel empVM =
                new EmpColorTempBrchMsgViewModel();
            empVM.EmpName = empModel.Name;
            empVM.DeptName = empModel.Department.Name;
            empVM.Color = "Red";
            empVM.Msg = "Hello Model";
            empVM.Branches = bracnches;
            return View("DetailsVM",empVM);

        }
       

        public IActionResult Edit(int id)
        {
            var emp = EmployeeRepository.GetById(id);
            List<Department> depts = DepartmentRepository.GetAll();
            EmpWithDeptListViewModel o = new EmpWithDeptListViewModel();
            o.Id = emp.Id;
            o.Name = emp.Name;
            o.Address = emp.Address;    
            o.ImageURL = emp.ImageURL;
            o.JobTitle = emp.JobTitle;
            o.Salary = emp.Salary;
            o.DeptId = emp.DeptId;
            o.DeptList = depts;
            return View("Edit",o);
        }
        [HttpPost]
        public IActionResult SaveEdit(EmpWithDeptListViewModel EmpFromRequest , int id)
        {
            if (EmpFromRequest.Name != null&& ModelState.IsValid)
            {
                var emp =new Employee();
                emp.Name = EmpFromRequest.Name;
                emp.Address = EmpFromRequest.Address;
                emp.Salary = EmpFromRequest.Salary; 
                emp.JobTitle = EmpFromRequest.JobTitle;
                emp.ImageURL = EmpFromRequest.ImageURL;
                emp.DeptId = EmpFromRequest.DeptId;
                emp.Id = id;
                //EmpFromRequest.
                EmployeeRepository.Update(emp);
                EmployeeRepository.Save();
                return RedirectToAction("Index");
            }

            EmpFromRequest.DeptList = DepartmentRepository.GetAll();
            return View("Edit", EmpFromRequest);
        }
        public IActionResult Delete(int id)
        {
            
            EmployeeRepository.Delete(id);
            EmployeeRepository.Save();
            return RedirectToAction("Index");
        }
        //public IActionResult CheckSalaryAndName(string Name,int Salary)
        //{
        //    if (Name == "abdo" && Salary == 5000)
        //    {
        //        return Json(true);
        //    }
        //    return Json(false); 
        //}
    }
}
