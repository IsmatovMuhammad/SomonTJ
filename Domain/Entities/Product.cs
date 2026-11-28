using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsActive { get; set; } = true;

    public int UserId { get; set; }
    public User? User { get; set; } = null!;

    public int CategoryId { get; set; }
    public Category? Category { get; set; } = null!;

    public int CityId { get; set; }
    public City? City { get; set; } = null!;
    public ICollection<Favorite> Favorites { get; set; } = [];
}
