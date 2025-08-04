using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("phone", Schema = "_wt_common")]
public class Phone : BaseEntity
{
    [Key]
    [Column("phone_id")]
    public Guid PhoneId { get; set; }

    [Required]
    [Column("contact_detail_id")]
    public Guid ContactDetailId { get; set; }

    [Required]
    [Column("phone_type_id")]
    public int PhoneTypeId { get; set; }

    [Required, MaxLength(20)]
    [Column("phone_number")]
    public required string PhoneNumber { get; set; }

    [Column("is_primary")]
    public bool IsPrimary { get; set; } = false;

    [ForeignKey("ContactDetailId")]
    public virtual ContactDetail? ContactDetail { get; set; }

    [ForeignKey("PhoneTypeId")]
    public virtual EnumPhoneType? PhoneType { get; set; }
}
