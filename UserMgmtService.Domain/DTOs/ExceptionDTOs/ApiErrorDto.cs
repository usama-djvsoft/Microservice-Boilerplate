using System;
using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs.ExceptionDTOs;

public class ApiErrorDto
{
    public required StatusCodeDetailDto StatusCode { get; set; }
    public required ErrorTypeDetailDto Type { get; set; }
    public required string Title { get; set; }
    public required string Detail { get; set; }
    public string? Instance { get; set; }
}
public class ApiErrorResponseDto
{
    public required MessageHeaderDto MessageHeader { get; set; }
    public List<ApiErrorDto> ApiErrors { get; set; } = [];
}
public class ErrorTypeDetailDto
{
    public required string Code { get; set; }
    public string? Description { get; set; }
}
public class StatusCodeDetailDto
{
    public required int Code { get; set; }
    public string? Description { get; set; }
}
public class ValidationErrorDto
{
    public required ErrorTypeDetailDto Type { get; set; }
    public required string Code { get; set; }
    public required string Detail { get; set; }
    public required ValidationErrorSourceDto Source { get; set; }
    public Dictionary<string, object>? Meta { get; set; }
}
public class ValidationErrorResponseDto
{
    public required MessageHeaderDto MessageHeader { get; set; }
    public List<ValidationErrorDto> ValidationErrors { get; set; } = [];
}
public class ValidationErrorSourceDto
{
    public required string Pointer { get; set; }
}