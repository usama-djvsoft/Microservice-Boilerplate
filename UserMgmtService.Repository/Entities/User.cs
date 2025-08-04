using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UserMgmtService.Repository.Entities;

[Table("user", Schema = "_wt_iam")]
public class User : BaseEntity
{
    [Key]
    [Column("user_id")]
    public Guid UserId { get; set; }

    [Required, MaxLength(100)]
    [Column("login_name")]
    public required string LoginName { get; set; }

    [Required, MaxLength(255)]
    [Column("password_salt")]
    public required string PasswordSalt { get; set; }

    [Required, MaxLength(255)]
    [Column("hashed_password")]
    public required string HashedPassword { get; set; }

    [MaxLength(50)]
    [Column("employee_id")]
    public required string EmployeeId { get; set; }

    [Required]
    [Column("contact_detail_id")]
    public Guid? ContactDetailId { get; set; }

    [Column("parent_org_unit_id")]
    public Guid? ParentOrgUnitId { get; set; }

    [Required]
    [Column("is_global_admin")]
    public bool IsGlobalAdmin { get; set; } = false;
    
    [Required]
    [Column("user_status_id")]
    public int UserStatusId { get; set; }

    [Required]
    [Column("sod_status_id")]
    public int SodStatusId { get; set; }

    [Column("checker_id")]
    public Guid? CheckerId { get; set; }

    [Required]
    [Column("sod_modified_date")]
    public DateTime SodModifiedDate { get; set; }

    [ForeignKey("ContactDetailId")]
    public required virtual ContactDetail ContactDetail { get; set; }
}