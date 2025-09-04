using System.ComponentModel.DataAnnotations;


public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();   // Primary Key (Globally Unique)

    [Required]
    [MaxLength(50)]
    public string Username { get; set; }

    [Required]
    [MaxLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string PasswordHash { get; set; }   // Hashed password (never store plain-text!)

    [MaxLength(20)]
    public string Role { get; set; } = "User";  // Default role (User, Admin, etc.)

    public bool IsActive { get; set; } = true;  // For soft-delete / deactivation

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

