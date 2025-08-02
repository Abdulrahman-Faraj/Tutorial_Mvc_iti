using System.Net.Http;
using Assigmnet_Mvc_iti.Data;
using Assigmnet_Mvc_iti.Filters;
using Assigmnet_Mvc_iti.Models;
using Assigmnet_Mvc_iti.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Assigmnet_Mvc_iti
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Framwork service : already decalre, already register




            //built in service : already decalre, need register



            builder.Services.AddDbContext<ITIContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString"));
            });
            //custom service 
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            //builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            //builder.Services.AddScoped<ICourseRepo, CourseRepo>();
            builder.Services.AddScoped(typeof(IGenericRepo<>),typeof(GenericRepo<>));

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            //builder.Services.AddDbContext<AssitiContext>(option =>
            //option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));    
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                
            });

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(option =>
            {
                option.Password.RequiredLength = 4;
                option.Password.RequireDigit = false;
                option.Password.RequireNonAlphanumeric = false;
                option.Password.RequireUppercase = false;
            }).AddEntityFrameworkStores<ITIContext>();

            //builder.Services.AddControllersWithViews(option =>
            //{
            //    option.Filters.Add(new HandelErrorAttribute()); 
            //});
            var app = builder.Build();

            //app.Use(async (httpContent, Next) => {
            //    await httpContent.Response.WriteAsync("1-Middleware\n");
            //    await Next.Invoke();
            //});
            //app.Use(async (httpContent, Next) => {
            //    await httpContent.Response.WriteAsync("2-Middleware\n");
            //    await Next.Invoke();
            //});
            //app.Run(async (httpContext) =>
            //{
            //    await httpContext.Response.WriteAsync("3-terminate\n");

            //});
            //app.Use();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseSession();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
