namespace BookADoc.Api.Models;

public class ApiError
{
  public string Code {get;set;} = string.Empty;
  public string Message {get;set;} = string.Empty;
  public string? Target {get;set;}
  public List<ApiError>? Details{get;set;}
}

public class ApiErrorResponse
{
  public string TraceId {get;set;} = string.Empty;
  public int StatusCode {get;set;}
  public List<ApiError> Errors {get;set;} = new();
}

public class ApiException(int statusCode, string code, string message): Exception(message)
{
  public int StatusCode {get;} = statusCode;
  public string Code {get;} = code;
}

public class UnauthorizedException(string message = "Unauthorized.") : ApiException(401, "UNAUTHORIZED", message);

public class ForbiddenException(string message = "You are not allowed to perform this action.") : ApiException(401, "FORBIDDEN", message);

public class ConflictException(string message): ApiException(409, "CONFLICT", message);
public class NotFoundException(string message): ApiException(404, "NOT_FOUND", message);