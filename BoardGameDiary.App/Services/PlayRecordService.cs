using BoardGameDiary.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BoardGameDiary.Services;

public class PlayRecordService
{
    private readonly StoreDbContextFactory _factory = new();
    private readonly AuthService _authService;

    public PlayRecordService(AuthService authService)
    {
        _authService = authService;
    }

    public List<PlayRecord> GetMyRecords()
    {
        if (_authService.CurrentUserId is not int userId)
            return new List<PlayRecord>();

        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.PlayRecords.AsNoTracking()
            .Include(r => r.BoardGame)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.PlayedOn)
            .ThenByDescending(r => r.Id)
            .ToList();
    }

    public PlayRecord? GetRecordById(int recordId)
    {
        if (_authService.CurrentUserId is not int userId)
            return null;

        using var db = _factory.CreateDbContext(Array.Empty<string>());

        return db.PlayRecords.AsNoTracking()
            .Include(r => r.BoardGame)
            .ThenInclude(g => g.GameCategory)
            .SingleOrDefault(r =>
                r.Id == recordId && r.UserId == userId);
    }

    public (bool Success, string Message) CreateRecord(
        int gameId,
        DateOnly playedOn,
        string impressions)
    {
        if (_authService.CurrentUserId is not int userId)
            return (false, "Please log in first.");

        impressions = impressions.Trim();

        string? error = ValidateRecord(playedOn, impressions);

        if (error != null)
            return (false, error);

        using var db = _factory.CreateDbContext(Array.Empty<string>());

        if (!db.BoardGames.Any(g => g.Id == gameId))
            return (false, "Game not found.");

        var record = new PlayRecord
        {
            BoardGameId = gameId,
            UserId = userId,
            PlayedOn = playedOn,
            Impressions = impressions
        };

        db.PlayRecords.Add(record);
        db.SaveChanges();

        return (true, "Play record created.");
    }

    public (bool Success, string Message) EditRecord(
        int recordId,
        DateOnly playedOn,
        string impressions)
    {
        if (_authService.CurrentUserId is not int userId)
            return (false, "Please log in first.");

        impressions = impressions.Trim();

        string? error = ValidateRecord(playedOn, impressions);

        if (error != null)
            return (false, error);

        using var db = _factory.CreateDbContext(Array.Empty<string>());

        var record = db.PlayRecords.SingleOrDefault(
            r => r.Id == recordId && r.UserId == userId);

        if (record == null)
            return (false, "Record not found or access denied.");

        record.PlayedOn = playedOn;
        record.Impressions = impressions;

        db.SaveChanges();

        return (true, "Play record updated.");
    }

    public (bool Success, string Message) DeleteRecord(int recordId)
    {
        if (_authService.CurrentUserId is not int userId)
            return (false, "Please log in first.");

        using var db = _factory.CreateDbContext(Array.Empty<string>());

        var record = db.PlayRecords.SingleOrDefault(
            r => r.Id == recordId && r.UserId == userId);

        if (record == null)
            return (false, "Record not found or access denied.");

        db.PlayRecords.Remove(record);
        db.SaveChanges();

        return (true, "Play record deleted.");
    }

    private static string? ValidateRecord(
        DateOnly playedOn,
        string impressions)
    {
        if (playedOn == DateOnly.MinValue ||
            playedOn > DateOnly.FromDateTime(DateTime.Today))
            return "Enter a valid date that is not in the future.";

        if (string.IsNullOrWhiteSpace(impressions))
            return "Impressions are required.";

        if (impressions.Length > 1000)
            return "Impressions must be at most 1000 characters.";

        return null;
    }
}