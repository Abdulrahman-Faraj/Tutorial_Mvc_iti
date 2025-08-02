using System.Security.Claims;
using Assigmnet_Mvc_iti.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assigmnet_Mvc_iti.Controllers
{
    public class ServicesController : Controller
    {
        private readonly IDepartmentRepository deptRepo;
        public ServicesController(IDepartmentRepository deptRepo)
        {
            this.deptRepo = deptRepo;
        }
        //[Authorize]
        public IActionResult TestAuth()
        {
            if (User.Identity.IsAuthenticated == true)
            {
                Claim idClaim = User.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier);
                string id = idClaim.Value;
                string Name = User.Identity.Name;
                Claim addressClaim = User.Claims.FirstOrDefault(c => c.Type == "userAddress");
                string address = addressClaim.Value;
                return Content($"Welcome {Name} \n id = {id} \n {address}");

            }
            return Content("Welcome Guest");

        }
        public IActionResult Index()//[FromServices]IDepartmentRepository deptRepo)
        {
            ViewBag.id = deptRepo.id;
            return View("Index");
        }
    }
}
