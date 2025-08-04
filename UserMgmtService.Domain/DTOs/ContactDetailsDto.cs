using System;

namespace UserMgmtService.Domain.DTOs;

public class ContactDetailsDto
{
    public Guid ContactDetailId { get; set; }
    public required ContactPersonNameDto ContactPersonName { get; set; }
    public List<EmailEntryDto> Emails { get; set; } = [];
    public List<PhoneEntryDto> Phones { get; set; } = [];
}
