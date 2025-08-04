using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs;

public class EnumNamePrefixDto
{
    public int? NamePrefixId { get; set; }

    [Required, MaxLength(50)]
    public required string Code { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;
}
