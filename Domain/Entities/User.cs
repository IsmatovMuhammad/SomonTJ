using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public bool IsActive { get; set; }

    public int CityId { get; set; }
    public City? City { get; set; }
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Favorite> Favorites { get; set; } = [];

}
