using System.ComponentModel.DataAnnotations;

namespace Domain.Entities;

public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<User> Users { get; set; } = [];
    public List<Product> Products { get; set; } = [];
}
