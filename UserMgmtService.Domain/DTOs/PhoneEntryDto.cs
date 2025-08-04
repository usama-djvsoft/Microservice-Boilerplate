namespace UserMgmtService.Domain.DTOs;

public class PhoneEntryDto
{
    public Guid? PhoneId { get; set; }
    public required EnumPhoneTypeDto Type { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Extension { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsVerified { get; set; }
    public string? Metadata { get; set; }
}
