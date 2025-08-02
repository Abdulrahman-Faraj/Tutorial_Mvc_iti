using System.Diagnostics.CodeAnalysis;

namespace Assigmnet_Mvc_iti.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ManagerName { get; set; }
        
        public List<Employee>? Employees { get; set; }

    }
}
