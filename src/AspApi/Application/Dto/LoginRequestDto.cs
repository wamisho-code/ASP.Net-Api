using System.ComponentModel.DataAnnotations;

namespace AspApi.Dto;

public record LoginRequestDto
{

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string Email { get; set;}
    [Required(ErrorMessage = "Password is required")]
    [StringLength(int.MaxValue,MinimumLength = 8)]
    public string Password { get; set; }
}