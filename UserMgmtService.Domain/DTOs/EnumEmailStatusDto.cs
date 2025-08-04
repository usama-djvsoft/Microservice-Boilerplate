using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs;

public record EnumEmailStatusDto(int? EmailStatusId, [property: Required, MaxLength(50)] string Code, [property: MaxLength(255)] string? Description)
{
    [Required]
    public bool IsActive { get; set; } = true;
}
