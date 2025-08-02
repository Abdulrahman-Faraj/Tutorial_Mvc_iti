using System.ComponentModel.DataAnnotations;

namespace Assigment_Day2_iti.Models
{
    public class UniqueNameAttribute : ValidationAttribute
    {
        public int max {  get; set; }
        public int min { get; set; }
        public string msg { get; set; }
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return null;
            }
            string newName = value.ToString();
            AssContext context = new AssContext();  
            Course crs = context.Course.FirstOrDefault(c => c.Name == newName);
            //Course course = (Course)validationContext.ObjectInstance;
            
            if (crs != null)
            {
                return new ValidationResult("Name must be Unique");
            }
            return ValidationResult.Success;
        }
    }
}
