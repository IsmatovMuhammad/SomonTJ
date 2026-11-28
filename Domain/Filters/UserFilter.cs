namespace Domain.Filters;

public class UserFilter
{
    public string? Search { get; set; }
    public string? Email { get; set; }
    public int? CityId { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
