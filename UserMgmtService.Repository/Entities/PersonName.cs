using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("person_name", Schema = "_wt_common")]
public class PersonName : BaseEntity
{
    [Key]
    [Column("person_name_id")]
    public Guid PersonNameId { get; set; }

    [Required]
    [Column("contact_detail_id")]
    public Guid ContactDetailId { get; set; }

    [Column("prefix_id")]
    public int? PrefixId { get; set; }

    [Required, MaxLength(100)]
    [Column("first_name")]
    public required string FirstName { get; set; }

    [MaxLength(100)]
    [Column("middle_name")]
    public string? MiddleName { get; set; }

    [Required, MaxLength(100)]
    [Column("last_name")]
    public required string LastName { get; set; }

    [Column("suffix_id")]
    public int? SuffixId { get; set; }

    [ForeignKey("ContactDetailId")]
    public virtual ContactDetail? ContactDetail { get; set; }

    [NotMapped]
    public string DisplayName => FirstName + " " + LastName;
}
