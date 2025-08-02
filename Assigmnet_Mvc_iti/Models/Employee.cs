using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Assigmnet_Mvc_iti.ViewModel;
using Microsoft.AspNetCore.Mvc;


namespace Assigmnet_Mvc_iti.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [UniqueNameValidation(ErrorMessage ="Name must be Unique")]
        public string Name { get; set; }
        [Range(1500,5000)]
        //[Remote(action:"CheckSalaryAndName",controller:"Employee",AdditionalFields ="Name",ErrorMessage ="Name must be abdo and Salary must be 5000")]
        public int Salary { get; set; }
        public string JobTitle { get; set; }
        public string? ImageURL { get; set; }
        public string? Address { get; set; }
        [ForeignKey("Department")]
        [Display(Name="Department")]
        public int DeptId { get; set; }
        public Department? Department { get; set; }


    }
    public class UniqueNameValidation : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return null;
            string Name = value.ToString();
            ITIContext context = new ITIContext();
            Employee emp = context.Employee.FirstOrDefault(e => e.Name.Contains(Name));
            EmpWithDeptListViewModel employee = (EmpWithDeptListViewModel)validationContext.ObjectInstance;
            
            if(emp != null && emp.Id != employee.Id)
            {
                return new ValidationResult("Name must be Unique");
            }
            return ValidationResult.Success;

        }
    }

}
