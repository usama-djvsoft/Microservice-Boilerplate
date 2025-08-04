using UserMgmtService.Domain.DTOs.ExceptionDTOs;

namespace UserMgmtService.Domain.Extensions;

// throw new ApiException(403, "AUTHORIZATION_ERROR", "Access Denied", "The requesting user does not have permission to create organizations.", "/orgs");

public class ApiException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }
    public string ErrorDescription { get; }
    public string Title { get; }
    public string? Instance { get; }

    public ApiException(int statusCode, string errorCode, string title, string detail, string? instance = null, string? description = null)
        : base(detail)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
        Title = title;
        ErrorDescription = description ?? detail;
        Instance = instance;
    }
}

public class ValidationErrorException : Exception
{
    public List<ValidationErrorDto> Errors { get; }

    public ValidationErrorException(List<ValidationErrorDto> errors)
    {
        Errors = errors;
    }
    public ValidationErrorException(string Code, string Detail, string Pointer, string TypeCode = "VALIDATION_ERROR")
    {
        Errors = [
            new ValidationErrorDto{
                Type = new ErrorTypeDetailDto { Code = TypeCode },
                Code = Code,
                Detail = Detail,
                Source = new ValidationErrorSourceDto { Pointer =  Pointer}
            }
        ];
    }
}