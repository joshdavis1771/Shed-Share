namespace ShedShare.Core.Exceptions;

public enum ErrorKind
{
  BadRequest,
  Forbidden,
  NotFound,
  Conflict
}

// Thrown when a rule says no. The API turns it into ProblemDetails JSON
// with the right status code (400, 403, 404 or 409).
public class ShedShareException(ErrorKind kind, string message) : Exception(message)
{
  public ErrorKind Kind { get; } = kind;

  public static ShedShareException BadRequest(string message) => new(ErrorKind.BadRequest, message);
  public static ShedShareException Forbidden(string message) => new(ErrorKind.Forbidden, message);
  public static ShedShareException NotFound(string message) => new(ErrorKind.NotFound, message);
  public static ShedShareException Conflict(string message) => new(ErrorKind.Conflict, message);
}
