using System.ComponentModel.DataAnnotations;

namespace UserMgmtService.Domain.DTOs;

public class ContactPersonNameDto
{
    public Guid? NameId { get; set; }

    public EnumNamePrefixDto? Prefix { get; set; }

    [Required, MaxLength(100)]
    public required string FirstName { get; set; }

    [MaxLength(100)]
    public string? MiddleName { get; set; }

    [Required, MaxLength(100)]
    public required string LastName { get; set; }

    public EnumNameSuffixDto? Suffix { get; set; }

    public bool IsPrimary { get; set; }

    public string DisplayName => FirstName + " " + LastName;
    public string? Metadata { get; set; }
}
