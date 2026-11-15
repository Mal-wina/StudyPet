using System.ComponentModel.DataAnnotations;

namespace BasicStudyPet.DTOs;

public class RegisterDto
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;   // shown as the nickname

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string ProfilePicture { get; set; } = string.Empty;
}