using BookADoc.Api.Helpers;
using BookADoc.Api.Models;

namespace BookADoc.Api.Middleware;

public class ErrorHandleMiddleware(RequestDelegate next)
{
  public async Task InvokeAsync(HttpContext context)
  {
    try
    {
      await next(context);
    }
    catch (FluentValidation.ValidationException ex)
    {
      context.Response.StatusCode = 422;
      var response = new ApiErrorResponse
      {
        TraceId = context.TraceIdentifier,
        StatusCode = 422, 
        Errors = ex.Errors.Select(e => new ApiError
        {
          Code = "VALIDATION_ERROR",
          Message = e.ErrorMessage,
          Target = e.PropertyName.ToCamelCase()
        }).ToList()
      };
      await context.Response.WriteAsJsonAsync(response);
    }
    catch(ApiException ex)
    {
      context.Response.StatusCode = ex.StatusCode;
      var response = new ApiErrorResponse
      {
        TraceId = context.TraceIdentifier,
        StatusCode = ex.StatusCode, 
        Errors = [ new ApiError{
          Code = ex.Code,
          Message = ex.Message
        }]
      };
      await context.Response.WriteAsJsonAsync(response);
    }
    catch (Exception ex)
    {
      context.Response.StatusCode = 500;
      var response = new ApiErrorResponse
      {
        TraceId = context.TraceIdentifier, 
        StatusCode = 500, 
        Errors = [new ApiError {
          Code = "INTERNAL_ERROR", 
          Message = "An unexpected error occurred."
        }]
      };
      await context.Response.WriteAsJsonAsync(response);
    }
  }
}