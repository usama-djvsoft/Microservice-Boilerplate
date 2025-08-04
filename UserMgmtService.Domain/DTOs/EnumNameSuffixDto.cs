using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs;

public class EnumNameSuffixDto
{
    public int? NameSuffixId { get; set; }

    [Required, MaxLength(10)]
    public required string Code { get; set; }

    [MaxLength(100)]
    public string? Description { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;
}
