using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("enum_event_outcome", Schema = "_wt_ref")]
public class EnumEventOutcome
{
    [Key]
    [Column("event_outcome_id")]
    public int EventOutcomeId { get; set; }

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
