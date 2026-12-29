using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ShedShare.Core.Exceptions;

namespace ShedShare.Api.Errors;

// Turns a rule that said no into ProblemDetails JSON with the right status code
public class ShedShareExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
  {
    if (exception is not ShedShareException ex) return false; // anything else is a real 500

    var status = ex.Kind switch
    {
      ErrorKind.BadRequest => StatusCodes.Status400BadRequest,
      ErrorKind.Forbidden => StatusCodes.Status403Forbidden,
      ErrorKind.NotFound => StatusCodes.Status404NotFound,
      ErrorKind.Conflict => StatusCodes.Status409Conflict,
      _ => StatusCodes.Status500InternalServerError,
    };
    httpContext.Response.StatusCode = status;

    return await problemDetails.TryWriteAsync(new ProblemDetailsContext
    {
      HttpContext = httpContext,
      Exception = exception,
      ProblemDetails = new ProblemDetails { Status = status, Title = ex.Message },
    });
  }
}
