namespace UserMgmtService.Domain.DTOs;

public class SortCriteriaDto
{
    public required string Field { get; set; }
    public SortOrderDto? Order { get; set; } = new SortOrderDto
    {
        Code = "ASC",
        Description = "Ascending order"
    };
    public SortNullHandling? Nulls { get; set; }
}
