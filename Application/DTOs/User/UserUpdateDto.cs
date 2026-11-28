namespace Application.DTOs.User;

public class UserUpdateDto
{
    public string FullName { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Email { get; set; } = null!;
    public int CityId { get; set; }
}
