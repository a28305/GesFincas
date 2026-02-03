using System.ComponentModel.DataAnnotations;

namespace GesFincas.Models.Dto;

public class UserDtoIn {
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(15, ErrorMessage = "Password must be 15 characters")] 
    public string Password { get; set; } = string.Empty;
}