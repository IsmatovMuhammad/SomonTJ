using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Application.DTOs;

public class ResetPasswordDto
{
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Token { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Парол бояд на камтар аз 6 аломат бошад.")]
    public string Password { get; set; } = string.Empty;
}
