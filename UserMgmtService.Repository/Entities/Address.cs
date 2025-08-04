using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("address", Schema = "_wt_common")]
public class Address : BaseEntity
{
    [Key]
    [Column("address_id")]
    public Guid AddressId { get; set; }

    [Required]
    [Column("contact_detail_id")]
    public Guid ContactDetailId { get; set; }

    [Required]
    [Column("address_type_id")]
    public int AddressTypeId { get; set; }

    [Required, MaxLength(200)]
    [Column("line1")]
    public required string Line1 { get; set; }

    [MaxLength(200)]
    [Column("line2")]
    public string? Line2 { get; set; }

    [Required, MaxLength(100)]
    [Column("city")]
    public required string City { get; set; }

    [Required, MaxLength(100)]
    [Column("state_province")]
    public required string StateProvince { get; set; }

    [Required, MaxLength(10)]
    [Column("postal_code")]
    public required string PostalCode { get; set; }

    [Required, MaxLength(2)]
    [Column("country_code")]
    public required string CountryCode { get; set; }

    [Column("is_primary")]
    public bool IsPrimary { get; set; } = false;

    [Column("is_mailing")]
    public bool IsMailing { get; set; } = false;

    [ForeignKey("ContactDetailId")]
    public virtual ContactDetail? ContactDetail { get; set; }

    [ForeignKey("AddressTypeId")]
    public virtual EnumAddressType? AddressType { get; set; }
}
