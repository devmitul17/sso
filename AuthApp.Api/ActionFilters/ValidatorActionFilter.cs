using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AuthApp.Api.Models;
using AuthApp.Api.Extensions;

namespace AuthApp.Api.ActionFilters
{
    /// <summary>
    /// 
    /// </summary>
    public class ValidatorActionFilter : IActionFilter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                var responese = new ApiResponse<object>();
                responese.IsError = true;
                responese.Errors = context.ModelState.ToErrorDictionary();
                context.Result = new BadRequestObjectResult(responese);
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Method intentionally left empty.
        }
    }
}
