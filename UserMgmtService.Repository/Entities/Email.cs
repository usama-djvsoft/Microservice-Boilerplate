using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("email", Schema = "_wt_common")]
public class Email : BaseEntity
{
    [Key]
    [Column("email_id")]
    public Guid EmailId { get; set; }

    [Required]
    [Column("contact_detail_id")]
    public Guid ContactDetailId { get; set; }

    [Required]
    [Column("email_type_id")]
    public int EmailTypeId { get; set; }

    [Required, EmailAddress, MaxLength(254)]
    [Column("email_address")]
    public required string EmailAddress { get; set; }

    [Column("is_primary")]
    public bool IsPrimary { get; set; } = false;

    [ForeignKey("ContactDetailId")]
    public virtual ContactDetail? ContactDetail { get; set; }

    [ForeignKey("EmailTypeId")]
    public virtual EnumEmailType? EmailType { get; set; }
}
