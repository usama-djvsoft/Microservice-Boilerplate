using Microsoft.Data.SqlClient;
using Npgsql;
using UserMgmtService.Domain.DTOs;
using UserMgmtService.Domain.DTOs.ExceptionDTOs;
using UserMgmtService.Domain.Extensions;

namespace UserMgmtService.Application.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _source = "org-management-api";

    public ExceptionHandlingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationErrorException vex)
        {
            context.Response.StatusCode = 400;
            context.Response.ContentType = "application/json";

            var response = new ValidationErrorResponseDto
            {
                MessageHeader = GenerateHeader(context),
                ValidationErrors = vex.Errors
            };

            await context.Response.WriteAsJsonAsync(response);
        }
        catch (ApiException aex)
        {
            context.Response.StatusCode = aex.StatusCode;
            context.Response.ContentType = "application/json";

            var response = new ApiErrorResponseDto
            {
                MessageHeader = GenerateHeader(context),
                ApiErrors = new List<ApiErrorDto>
                {
                    new ApiErrorDto
                    {
                        StatusCode = new StatusCodeDetailDto { Code = aex.StatusCode, Description = aex.ErrorDescription },
                        Type = new ErrorTypeDetailDto { Code = aex.ErrorCode, Description = aex.Message },
                        Title = aex.Title,
                        Detail = aex.Message,
                        Instance = aex.Instance
                    }
                }
            };

            await context.Response.WriteAsJsonAsync(response);
        }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, apiError) = HandleDatabaseException(ex, context.Request.Path);

            context.Response.StatusCode = statusCode;

            var response = new ApiErrorResponseDto
            {
                MessageHeader = GenerateHeader(context),
                ApiErrors = new List<ApiErrorDto> { apiError }
            };

            await context.Response.WriteAsJsonAsync(response);
        }

    }

    #region private
    private static (int StatusCode, ApiErrorDto ApiError) HandleDatabaseException(Exception ex, PathString path)
    {
        int statusCode = 500;
        string title = "Unhandled Exception";
        string errorCode = "INTERNAL_ERROR";
        string detail = "An unexpected error occurred. Please contact support.";

        var rootEx = GetInnermostException(ex);

        if (rootEx is PostgresException pgEx)
        {
            (statusCode, title, errorCode, detail) = pgEx.SqlState switch
            {
                "23505" => (409, "Duplicate Record", "DUPLICATE_ENTRY", ExtractFriendlyPostgresMessage(pgEx, "This record already exists.")),
                "23503" => (409, "Reference Error", "FOREIGN_KEY_VIOLATION", ExtractFriendlyPostgresMessage(pgEx, "Cannot delete or update because it is referenced by other data.")),
                "23502" => (400, "Missing Required Field", "NOT_NULL_VIOLATION", ExtractFriendlyPostgresMessage(pgEx, "A required field is missing.")),
                _ => (500, "Database Error", pgEx.SqlState, pgEx.Message)
            };
        }
        else if (rootEx is SqlException sqlEx)
        {
            (statusCode, title, errorCode, detail) = sqlEx.Number switch
            {
                2601 => (409, "Duplicate Record", "DUPLICATE_ENTRY", ExtractFriendlySqlMessage(sqlEx, "This record already exists.")),
                547 => (409, "Reference Error", "FOREIGN_KEY_VIOLATION", ExtractFriendlySqlMessage(sqlEx, "This item is used in other records and cannot be deleted or updated.")),
                515 => (400, "Missing Required Field", "NOT_NULL_VIOLATION", ExtractFriendlySqlMessage(sqlEx, "A required field is missing.")),
                _ => (500, "Database Error", $"SQL_{sqlEx.Number}", sqlEx.Message)
            };
        }

        var apiError = new ApiErrorDto
        {
            StatusCode = new StatusCodeDetailDto { Code = statusCode, Description = title },
            Type = new ErrorTypeDetailDto { Code = errorCode, Description = detail },
            Title = title,
            Detail = detail,
            Instance = path
        };

        return (statusCode, apiError);
    }

    private static Exception GetInnermostException(Exception ex)
    {
        while (ex.InnerException != null)
            ex = ex.InnerException;

        return ex;
    }

    private static string ExtractFriendlyPostgresMessage(PostgresException ex, string fallback)
    {
        if (!string.IsNullOrWhiteSpace(ex.ConstraintName))
        {
            return ex.ConstraintName switch
            {
                "uq_users_email" => "This email address is already in use.",
                _ => fallback
            };
        }

        return fallback;
    }

    private static string ExtractFriendlySqlMessage(SqlException ex, string fallback)
    {
        // You can analyze the message or error number, or match known constraint names in ex.Message
        if (ex.Message.Contains("uq_org_unit_code", StringComparison.OrdinalIgnoreCase))
            return "This organization code is already in exist.";

        return fallback;
    }

    private MessageHeaderDto GenerateHeader(HttpContext context)
    {
        return new MessageHeaderDto
        {
            MessageId = Guid.NewGuid(),
            CorrelationId = Guid.NewGuid(),
            MessageTimeStamp = DateTime.UtcNow,
            Source = _source,
            TotalRecords = 0
        };
    }
    #endregion
}
