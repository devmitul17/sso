using AuthApp.Api.Models;
using AuthApp.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AuthApp.Api.Attributes
{
    /// <summary>
    /// Represents a filter that handles exceptions thrown by action methods.
    /// </summary>
    public class ApiExceptionFilterAttribute : TypeFilterAttribute
    {
        /// <summary>
        /// Represents a filter that handles exceptions thrown by action methods.
        /// </summary>
        public ApiExceptionFilterAttribute() : base(typeof(ApiExceptionFilter))
        {
        }
        /// <summary>
        /// Represents a filter that handles exceptions thrown by action methods.
        /// </summary>
        public class ApiExceptionFilter : IActionFilter, IOrderedFilter
        {
            /// <summary>
            /// Represents a filter that handles exceptions thrown by action methods.
            /// </summary>
            public int Order { get; set; } = int.MaxValue - 10;
            /// <summary>
            /// Called before the action method executes.
            /// </summary>
            /// <param name="context"></param>
            public void OnActionExecuting(ActionExecutingContext context) { }
            /// <summary>
            /// /// Called after the action method executes.
            /// </summary>
            /// <param name="context"></param>
            public void OnActionExecuted(ActionExecutedContext context)
            {
                var exception = context.Exception;
                if (exception != null)
                {
                    var loggerFactory = context.HttpContext.RequestServices.GetService<ILoggerFactory>();
                    if (loggerFactory != null)
                    {
                        var logMessage = $"Error when processing request: {context.HttpContext.Request.QueryString}";
                        loggerFactory.CreateLogger("ExceptionHandler").LogError(exception, logMessage);
                    }

                    var message = "";
                    var env = context.HttpContext.RequestServices.GetService<IHostEnvironment>();
                    if (env!.IsDevelopment())
                    {
                        message = exception.Message;
                    }
                    else
                    {
                        message = "An error occurred while processing your request.";
                    }

                    var apiResponse = new ApiResponse<object> { IsError = true, };

                    if (exception is ApiException apiEx)
                    {
                        apiResponse.Message = message;
                        context.Result = new BadRequestObjectResult(apiResponse);
                    }
                    else
                    {
                        apiResponse.Message = message;
                        context.Result = new ObjectResult(apiResponse) { StatusCode = 500 };
                    }

                    context.ExceptionHandled = true;
                }
            }
        }
    }
}
