using eCommerce.SharedLibrary.Logs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace eCommerce.SharedLibrary.Middleware
{
    public class GlobalException(RequestDelegate next)
    {
        public async Task InvokeAsync (HttpContext context)
        {
            string message = "sorry, internal server error occurred. Kindly try again";
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string title = "Error";

            try {
                await next(context);

                // check if response is too many request// 429 status code.
                if(context.Response.StatusCode == StatusCodes.Status429TooManyRequests)
                {
                    title = "Warning";
                    message = "Too many request made";
                    statusCode = (int) StatusCodes.Status429TooManyRequests;
                    await ModifyHeader(context, title, message, statusCode);

                }
                // if response is UnAuthorised // 401 status code
                if(context.Response.StatusCode == StatusCodes.Status401Unauthorized)
                {
                    title = "Alert";
                    message = "You are not authorieed to access";
                    statusCode = (int)StatusCodes.Status401Unauthorized;
                    await ModifyHeader(context, title, message, statusCode);
                }

                // if response is Forbidden // 403 status code
                if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
                {
                    title = "Alert";
                    message = "You are not authorieed to access";
                    statusCode = (int)StatusCodes.Status403Forbidden;
                    await ModifyHeader(context, title, message, statusCode);
                }
            }
            catch (Exception ex) {
                // Log original Exceptions / File , Debugger ,Console 
                LogException.LogExceptions(ex);

                // Check if exceptions is timeout //408 request
                if(ex is TaskCanceledException || ex is TimeoutException)
                {
                    title = "Out if Time";
                    message = "Request timeout..Try again";
                    statusCode = StatusCodes.Status408RequestTimeout;
                }

                // Default
                await ModifyHeader(context,title,message, statusCode);

            }
        }

        private static async Task ModifyHeader(HttpContext context, string title, string message, int statusCode)
        {
            // display scary-free message to client
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new ProblemDetails() { 
                Detail = message,
                Status = statusCode,
                Title = title,
            }), CancellationToken.None );
            return;
            
        }
    }
}
