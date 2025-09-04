using System.ComponentModel.DataAnnotations;


public class UserDTO
{

    [Required]
    [MaxLength(50)]
    public string Username { get; set; }

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string PasswordHash { get; set; }

    [MaxLength(20)]
    public string Role { get; set; }

}

