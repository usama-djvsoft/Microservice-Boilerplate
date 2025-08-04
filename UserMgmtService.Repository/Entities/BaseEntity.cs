using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

public abstract class BaseEntity
{
    [Column("created_by")]
    public Guid CreatedBy { get; set; }

    [Required]
    [Column("created_date")]
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [Column("last_modified_by")]
    public Guid? LastModifiedBy { get; set; }

    [Required]
    [Column("last_modified_date")]
    public DateTime LastModifiedDate { get; set; } = DateTime.UtcNow;
}