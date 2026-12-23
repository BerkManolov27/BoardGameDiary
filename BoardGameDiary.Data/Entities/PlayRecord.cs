using System.ComponentModel.DataAnnotations;

namespace BoardGameDiary.Data.Entities;

public class PlayRecord
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int BoardGameId { get; set; }

    // Navigation property
    public BoardGame BoardGame { get; set; } = null!;
    
    public DateOnly PlayedOn { get; set; }

    [Required]
    [MaxLength(1000)]
    public string Impressions { get; set; } = string.Empty;
}