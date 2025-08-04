namespace UserMgmtService.Domain.DTOs;

public class MessageHeaderDto
{
    public required Guid MessageId { get; set; }
    public required DateTime MessageTimeStamp { get; set; }
    public required int TotalRecords { get; set; }
    public string? Source { get; set; }
    public Guid? CorrelationId { get; set; }
    public EnumMessagePriorityDto? Priority { get; set; }
    public SortCriteriaDto? Sorting { get; set; }
    public string? Metadata { get; set; }

}
