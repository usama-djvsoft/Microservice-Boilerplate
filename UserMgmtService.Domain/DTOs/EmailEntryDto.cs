namespace UserMgmtService.Domain.DTOs;

public class EmailEntryDto
{
    public Guid? EmailId { get; set; }
    public required EnumEmailTypeDto Type { get; set; }
    public required string Email { get; set; }
    public bool IsPrimary { get; set; }
    public EnumEmailStatusDto? Status { get; set; }
    public DateTime? VerificationDate { get; set; }
    public string? Metadata { get; set; }
}
