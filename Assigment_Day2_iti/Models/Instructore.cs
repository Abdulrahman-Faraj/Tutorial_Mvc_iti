using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.X509Certificates;

namespace Assigment_Day2_iti.Models
{
    public class Instructore
    {
        
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public decimal Salary { get; set; }
        public string? Address { get; set; }

        [ForeignKey("Department")]
        public int Dept_Id { get; set; }
        public Department Department { get; set; }

        [ForeignKey("Course")]
        public int Crs_Id { get; set; }
        public Course Course { get; set; }
    }
}
