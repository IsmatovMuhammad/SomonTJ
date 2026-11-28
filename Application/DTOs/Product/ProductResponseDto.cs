namespace Application.DTOs.Product;

public class ProductResponseDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public int UserId { get; set; }
    public int CityId { get; set; }
}
