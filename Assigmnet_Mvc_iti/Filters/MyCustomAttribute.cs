using Microsoft.AspNetCore.Mvc.Filters;

namespace Assigmnet_Mvc_iti.Filters
{
    public class MyCustomAttribute :Attribute,IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
            throw new NotImplementedException();
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            //context
            //throw new NotImplementedException();
        }
    }
}
