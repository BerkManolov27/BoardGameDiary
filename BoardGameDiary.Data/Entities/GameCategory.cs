using System.ComponentModel.DataAnnotations;

namespace BoardGameDiary.Data.Entities;

public class GameCategory
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    public ICollection<BoardGame> BoardGames { get; set; }
        = new List<BoardGame>();
}