using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("contact_detail", Schema = "_wt_common")]
public class ContactDetail : BaseEntity
{
    [Key]
    [Column("contact_detail_id")]
    public Guid ContactDetailId { get; set; }

    public virtual ICollection<Phone> Phones { get; set; } = [];
    public virtual ICollection<Email> Emails { get; set; } = [];
    public virtual ICollection<Address> Addresses { get; set; } = [];
    public required virtual PersonName PersonName { get; set; }
}
