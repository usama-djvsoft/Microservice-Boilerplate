using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("enum_auditable_action", Schema = "_wt_ref")]
public class EnumAuditableAction
{
    [Key]
    [Column("auditable_action_id")]
    public int AuditableActionId { get; set; }

    [Required, MaxLength(25)]
    [Column("code")]
    public required string Code { get; set; }

    [MaxLength(100)]
    [Column("description_")]
    public string? Description { get; set; }

    [Required]
    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}
