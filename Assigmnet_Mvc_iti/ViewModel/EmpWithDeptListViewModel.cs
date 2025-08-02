using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Assigmnet_Mvc_iti.Models;

namespace Assigmnet_Mvc_iti.ViewModel
{
    public class EmpWithDeptListViewModel
    {
        public int Id { get; set; }
        //[Display(Name="Full Name")]
        //[DataType(DataType.Password)]
        [UniqueNameValidation(ErrorMessage = "Name must be Unique")]

        public string Name { get; set; }
        [Range(1500, 5000)]

        public int Salary { get; set; }
        public string JobTitle { get; set; }
        public string? ImageURL { get; set; }
        public string? Address { get; set; }
        
        public int DeptId { get; set; }

        public List<Department>? DeptList { get; set; }
    }
}
