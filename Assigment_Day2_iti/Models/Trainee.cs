using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Assigment_Day2_iti.Models
{
    public class Trainee
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string? ImageUrl { get; set; }
        public string? Address { get; set; }
        public int Grade { get; set; }
        [ForeignKey("Department")]
        public int DeptId {  get; set; }
        public Department Department { get; set; }
        public List<crsResult>? CrsResult { get; set; }




    }
}
