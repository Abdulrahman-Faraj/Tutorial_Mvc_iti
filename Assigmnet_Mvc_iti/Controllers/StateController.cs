using Microsoft.AspNetCore.Mvc;

namespace Assigmnet_Mvc_iti.Controllers
{
    public class StateController : Controller
    {
        public IActionResult SetSession(string name)
        {
            //logic
            HttpContext.Session.SetString("Name", name);

            HttpContext.Session.SetInt32("Age", 21);

            return Content("Data Session Save Success");

        }

        public IActionResult GetSession()
        {
           string n =  HttpContext.Session.GetString("Name");
            int g = HttpContext.Session.GetInt32("Age").Value;
            //int? g = HttpContext.Session.GetInt32("Age");
            return Content($"name {n}, age {g}");
        }

        public IActionResult SetCookie()
        {
            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddDays(1);
            //session cookie
            //presistent cookie
            HttpContext.Response.Cookies.Append("Name", "Ahmed");
            HttpContext.Response.Cookies.Append("Age", "21",options);
            return Content("Cookie Save");

        }
        public IActionResult GetCookie()
        {
            string name = HttpContext.Request.Cookies["Name"];
            string age = HttpContext.Request.Cookies["Age"];
            return Content($"name {name} age {age}");

        }
    }
}
