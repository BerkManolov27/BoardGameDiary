using System.ComponentModel.DataAnnotations;

namespace BoardGameDiary.Data.Entities;

public class BoardGame
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    // Foreign key
    public int GameCategoryId { get; set; }

    // Navigation property
    public GameCategory GameCategory { get; set; } = null!;
    
    // Navigation property
    public ICollection<PlayRecord> PlayRecords { get; set; }
        = new List<PlayRecord>();
}