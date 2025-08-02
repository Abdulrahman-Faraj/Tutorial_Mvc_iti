using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.VisualStudio.Web.CodeGeneration.EntityFrameworkCore;

namespace Assigmnet_Mvc_iti.Filters
{
    public class HandelErrorAttribute : Attribute,IExceptionFilter 
    {
        public void OnException(ExceptionContext context)
        {
            ViewResult viewResult   = new ViewResult();
            viewResult.ViewName = "Error";
           //catch
           //ContentResult contentResult = new ContentResult();
           // contentResult.Content = "Some Exception Throw";
           context.Result = viewResult;
        }
    }
}
