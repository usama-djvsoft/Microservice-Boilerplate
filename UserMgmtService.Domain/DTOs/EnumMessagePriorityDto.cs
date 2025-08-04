using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs;

public class EnumMessagePriorityDto
{
    public int MessagePriorityId { get; set; }

    [Required, MaxLength(50)]
    public required string Code { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public bool IsActive { get; set; } = true;
}
