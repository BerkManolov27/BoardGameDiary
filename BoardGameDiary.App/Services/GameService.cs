using BoardGameDiary.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardGameDiary.Services;

public class GameService
{
    private readonly StoreDbContextFactory _factory = new();

    public List<BoardGame> GetAllGames()
    {
        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.BoardGames.AsNoTracking()
            .Include(g => g.GameCategory)
            .OrderBy(g => g.Title)
            .ToList();
    }

    public List<BoardGame> SearchGames(string title)
    {
        title = title.Trim();

        if (string.IsNullOrWhiteSpace(title))
            return new List<BoardGame>();

        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.BoardGames.AsNoTracking()
            .Include(g => g.GameCategory)
            .Where(g => g.Title.Contains(title))
            .OrderBy(g => g.Title)
            .ToList();
    }

    public List<GameCategory> GetAllCategories()
    {
        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.GameCategories.AsNoTracking()
            .OrderBy(c => c.Name)
            .ToList();
    }

    public List<BoardGame> GetGamesByCategory(int categoryId)
    {
        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.BoardGames.AsNoTracking()
            .Include(g => g.GameCategory)
            .Where(g => g.GameCategoryId == categoryId)
            .OrderBy(g => g.Title)
            .ToList();
    }

    public BoardGame? GetGameById(int gameId)
    {
        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.BoardGames.AsNoTracking()
            .Include(g => g.GameCategory)
            .SingleOrDefault(g => g.Id == gameId);
    }
}