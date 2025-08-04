using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("enum_object_type", Schema = "_wt_ref")]
public class EnumObjectType
{
    [Key]
    [Column("object_type_id")]
    public int ObjectTypeId { get; set; }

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
