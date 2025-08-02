using Microsoft.EntityFrameworkCore;

namespace Assigment_Day2_iti.Models
{
    public class AssContext : DbContext
    {
        
        public DbSet<Course> Course { get; set; }
        public DbSet<Trainee>  Trainee { get; set; }
        public DbSet<Department> Department { get; set; }
        public DbSet<Instructore> Instructore {  get; set; }
        public DbSet<crsResult> CrsResults { get; set; }
        public AssContext() : base()
        {

        }
        public AssContext(DbContextOptions option) : base(option)
        {
            
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    base.OnConfiguring(optionsBuilder);
        //    optionsBuilder.UseSqlServer(
        //        "Data Source=.;Initial Catalog=Ass_Day2_iti;Integrated Security=True;Encrypt=False;Trust Server Certificate=True")
        //        .LogTo(Console.WriteLine,LogLevel.Information);
        
        
        
        
        //}




    }
}
