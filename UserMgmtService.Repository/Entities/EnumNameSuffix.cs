using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("enum_name_suffix", Schema = "_wt_ref")]
public class EnumNameSuffix
{
    [Key]
    [Column("name_suffix_id")]
    public int NameSuffixId { get; set; }

    [Required, MaxLength(10)]
    [Column("code")]
    public required string Code { get; set; }

    [MaxLength(100)]
    [Column("description_")]
    public string? Description { get; set; }

    [Required]
    [Column("is_active")]
    public bool IsActive { get; set; } = true;
}
