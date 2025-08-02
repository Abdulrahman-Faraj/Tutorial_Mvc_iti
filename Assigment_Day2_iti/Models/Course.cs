using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.Design.Serialization;

namespace Assigment_Day2_iti.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(30)]
        public string Name { get; set; }
       
        public int Degree { get; set; }
    
        public int MinDegree { get; set; }
     
        public int Hours { get; set; }

        
        [ForeignKey("Department")]
        public int DeptId { get; set; }
        public Department Department { get; set; }

        public List<crsResult>? CrsResult { get; set; }
        public List<Instructore>? Instructore { get; set; }


    }
}
