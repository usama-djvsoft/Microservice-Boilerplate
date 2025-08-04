using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("enum_general_status", Schema = "_wt_ref")]
public class EnumGeneralStatus
{
    [Key]
    [Column("general_status_id")]
    public int GeneralStatusId { get; set; }

    [Required, MaxLength(50)]
    [Column("code")]
    public required string Code { get; set; }

    [MaxLength(500)]
    [Column("description_")]
    public string? Description { get; set; }

    [Required]
    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}
