namespace Domain.Filters;

public class ProductFilter
{
    public string? Search { get; set; }
    public int? CategoryId { get; set; }
    public int? CityId { get; set; }
    public int? UserId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
