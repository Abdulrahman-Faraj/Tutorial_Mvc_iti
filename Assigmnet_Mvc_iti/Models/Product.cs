using System.ComponentModel.DataAnnotations;

namespace Assigmnet_Mvc_iti.Models
{
    public class Product
    {
        //[Key]
        public int id { get; set; }
        //[Required,MaxLength(30)]
        public string ProductName { get; set; }
        //[MaxLength(100)]
        public string Description { get; set; }
        //[Required]
        public decimal Price { get; set; }  
        


    }
}
