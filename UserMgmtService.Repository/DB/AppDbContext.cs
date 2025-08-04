using System;
using Microsoft.EntityFrameworkCore;
using UserMgmtService.Repository.Entities;

namespace UserMgmtService.Repository.DB;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public virtual DbSet<EnumObjectType> EnumObjectTypes { get; set; }
    public virtual DbSet<EnumGeneralStatus> EnumGeneralStatuses { get; set; }
    public virtual DbSet<EnumSodStatus> EnumSodStatuses { get; set; }
    public virtual DbSet<EnumAddressType> EnumAddressTypes { get; set; }
    public virtual DbSet<EnumPhoneType> EnumPhoneTypes { get; set; }
    public virtual DbSet<EnumEmailType> EnumEmailTypes { get; set; }
    public virtual DbSet<EnumAuditableAction> EnumAuditableActions { get; set; }
    public virtual DbSet<EnumEventOutcome> EnumEventOutcomes { get; set; }
    public virtual DbSet<EnumNamePrefix> EnumNamePrefixes { get; set; }
    public virtual DbSet<EnumNameSuffix> EnumNameSuffixes { get; set; }
    public virtual DbSet<ContactDetail> ContactDetails { get; set; }
    public virtual DbSet<PersonName> PersonNames { get; set; }
    public virtual DbSet<Phone> Phones { get; set; }
    public virtual DbSet<Email> Emails { get; set; }
    public virtual DbSet<Address> Addresses { get; set; }
    public virtual DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }

}
