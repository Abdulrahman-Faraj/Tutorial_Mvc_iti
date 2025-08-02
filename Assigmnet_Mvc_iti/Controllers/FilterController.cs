using Assigmnet_Mvc_iti.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Assigmnet_Mvc_iti.Controllers
{
    //[HandelError]
   // [Authorize]
    public class FilterController : Controller
    {
        //[AllowAnonymous]
        public IActionResult Index()
        {
            throw new Exception("Exception Fr index");
        }
        public IActionResult Index2()
        {
            throw new Exception("Exception Fr index");
        }
    }
}
