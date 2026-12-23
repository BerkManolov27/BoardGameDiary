using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace BoardGameDiary.Data.Entities;

// Index attribute to enforce uniqueness on the Username property
[Index(nameof(Username), IsUnique = true)]
public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string PasswordHash { get; set; } = string.Empty;

    // Navigation property
    public ICollection<PlayRecord> PlayRecords { get; set; }
        = new List<PlayRecord>();
}