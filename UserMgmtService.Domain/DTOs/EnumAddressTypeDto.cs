using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs;

public class EnumAddressTypeDto
{

    [Required, MaxLength(50)]
    public required string Code { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
}
