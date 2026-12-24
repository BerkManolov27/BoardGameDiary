using System.Globalization;
using BoardGameDiary.Data.Entities;
using BoardGameDiary.Services;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BoardGameDiary.UI;

public class ConsoleMenu
{
    private readonly AuthService _authService = new();
    private readonly GameService _gameService = new();
    private readonly PlayRecordService _recordService;

    public ConsoleMenu()
    {
        _recordService = new PlayRecordService(_authService);
    }

    public void Run()
    {
        while (true)
        {
            DrawDashboard();

            string? choice = ConsoleUi.Prompt("Select an option:");

            if (choice is null or "0")
            {
                ConsoleUi.Line("  Goodbye!", ConsoleColor.Cyan);
                return;
            }

            try
            {
                switch (choice)
                {
                    case "1" when !_authService.IsLoggedIn:
                        Register();
                        break;

                    case "2" when !_authService.IsLoggedIn:
                        Login();
                        break;

                    case "3" when _authService.IsLoggedIn:
                        ConsoleUi.Screen("Account / Sign out");
                        ShowResult(_authService.Logout());
                        break;

                    case "4":
                        ConsoleUi.Screen("Catalog / All games");
                        PrintGames(_gameService.GetAllGames());
                        break;

                    case "5":
                        SearchGames();
                        break;

                    case "6":
                        FilterGames();
                        break;

                    case "7" when _authService.IsLoggedIn:
                        AddRecord();
                        break;

                    case "8" when _authService.IsLoggedIn:
                        ConsoleUi.Screen("My diary / Play history");
                        PrintRecords(_recordService.GetMyRecords());
                        break;

                    case "9" when _authService.IsLoggedIn:
                        ShowRecord();
                        break;

                    case "10" when _authService.IsLoggedIn:
                        EditRecord();
                        break;

                    case "11" when _authService.IsLoggedIn:
                        DeleteRecord();
                        break;

                    default:
                        ConsoleUi.Result(
                            false, "Invalid option or access denied.");
                        break;
                }
            }
            catch (SqlException)
            {
                ConsoleUi.Result(
                    false, "Database connection or query failed.");
            }
            catch (DbUpdateException)
            {
                ConsoleUi.Result(
                    false, "The database could not save the change.");
            }
            catch (IOException)
            {
                ConsoleUi.Result(
                    false, "Check the appsettings.json file.");
            }
            catch (InvalidOperationException)
            {
                ConsoleUi.Result(
                    false, "Operation failed. Check the configuration.");
            }

            ConsoleUi.Pause();
        }
    }

    private void DrawDashboard()
    {
        ConsoleUi.Screen("Dashboard");

        if (_authService.IsLoggedIn)
        {
            ConsoleUi.Line(
                $"  ● Signed in as {_authService.CurrentUsername}",
                ConsoleColor.Green);
        }
        else
        {
            ConsoleUi.Line("  ○ Guest mode", ConsoleColor.Yellow);
        }

        ConsoleUi.Section("Explore");

        ConsoleUi.Option("4", "Browse all games");
        ConsoleUi.Option("5", "Search by title");
        ConsoleUi.Option("6", "Browse by category");

        if (_authService.IsLoggedIn)
        {
            ConsoleUi.Section("My diary");

            ConsoleUi.Option("7", "Add a play record");
            ConsoleUi.Option("8", "View play history");
            ConsoleUi.Option("9", "Record details");
            ConsoleUi.Option("10", "Edit a record");
            ConsoleUi.Option("11", "Delete a record");
        }

        ConsoleUi.Section("Account");

        if (_authService.IsLoggedIn)
        {
            ConsoleUi.Option("3", "Sign out");
        }
        else
        {
            ConsoleUi.Option("1", "Create an account");
            ConsoleUi.Option("2", "Sign in");
        }

        ConsoleUi.Option("0", "Exit application");

        Console.WriteLine();
    }

    private void Register()
    {
        ConsoleUi.Screen(
            "Account / Create account",
            "Password: at least 8 characters.");

        string username = ConsoleUi.Prompt("Username:") ?? "";
        string password = ConsoleUi.Password("Password:");
        string confirmation = ConsoleUi.Password("Confirm password:");

        ShowResult(
            _authService.Register(username, password, confirmation));
    }

    private void Login()
    {
        ConsoleUi.Screen("Account / Sign in");

        string username = ConsoleUi.Prompt("Username:") ?? "";
        string password = ConsoleUi.Password("Password:");

        ShowResult(_authService.Login(username, password));
    }

    private void SearchGames()
    {
        ConsoleUi.Screen("Catalog / Search");

        string? title = ConsoleUi.Prompt("Game title:");

        if (string.IsNullOrWhiteSpace(title))
        {
            ConsoleUi.Result(false, "Enter a search term.");
            return;
        }

        PrintGames(_gameService.SearchGames(title));
    }

    private void FilterGames()
    {
        ConsoleUi.Screen("Catalog / Categories");

        var categories = _gameService.GetAllCategories();

        foreach (var category in categories)
        {
            ConsoleUi.Option(category.Id.ToString(), category.Name);
        }

        int? id = ReadId("Category ID (blank to cancel):");

        if (id == null)
            return;

        if (!categories.Any(c => c.Id == id.Value))
        {
            ConsoleUi.Result(false, "Category not found.");
            return;
        }

        ConsoleUi.Screen("Catalog / " +
            categories.Single(c => c.Id == id.Value).Name);

        PrintGames(_gameService.GetGamesByCategory(id.Value));
    }

    private void AddRecord()
    {
        ConsoleUi.Screen("My diary / Add a play");

        PrintGames(_gameService.GetAllGames());

        int? id = ReadId("Game ID (blank to cancel):");

        if (id == null)
            return;

        var game = _gameService.GetGameById(id.Value);

        if (game == null)
        {
            ConsoleUi.Result(false, "Game not found.");
            return;
        }

        ConsoleUi.Section(game.Title);

        var date = ReadDate(DateOnly.FromDateTime(DateTime.Today));

        if (date == null)
            return;

        string? impressions = ConsoleUi.Prompt("Your impressions:");

        if (impressions == null)
            return;

        ShowResult(_recordService.CreateRecord(
            game.Id, date.Value, impressions));
    }

    private PlayRecord? SelectRecord()
    {
        PrintRecords(_recordService.GetMyRecords());

        int? id = ReadId("Record ID (blank to cancel):");

        if (id == null)
            return null;

        var record = _recordService.GetRecordById(id.Value);

        if (record == null)
            ConsoleUi.Result(false, "Record not found or access denied.");

        return record;
    }

    private void ShowRecord()
    {
        ConsoleUi.Screen("My diary / Record details");

        var record = SelectRecord();

        if (record == null)
            return;

        ConsoleUi.Section(record.BoardGame.Title);

        ConsoleUi.Line(
            $"  Category   {record.BoardGame.GameCategory.Name}");

        ConsoleUi.Line(
            $"  Played on  {record.PlayedOn:yyyy-MM-dd}");

        ConsoleUi.Section("Impressions");

        ConsoleUi.Line("  " + record.Impressions, ConsoleColor.White);
    }

    private void EditRecord()
    {
        ConsoleUi.Screen("My diary / Edit record");

        var record = SelectRecord();

        if (record == null)
            return;

        ConsoleUi.Section(record.BoardGame.Title);

        ConsoleUi.Line(
            "  Current impressions: " + record.Impressions);

        var date = ReadDate(record.PlayedOn);

        if (date == null)
            return;

        string? impressions = ConsoleUi.Prompt(
            "New impressions (blank to keep existing):");

        if (impressions == null)
            return;

        if (impressions.Length == 0)
            impressions = record.Impressions;

        ShowResult(_recordService.EditRecord(
            record.Id, date.Value, impressions));
    }

    private void DeleteRecord()
    {
        ConsoleUi.Screen("My diary / Delete record");

        var record = SelectRecord();

        if (record == null)
            return;

        ConsoleUi.Line(
            $"  Delete {record.BoardGame.Title}?" +
            $" ({record.PlayedOn:yyyy-MM-dd})",
            ConsoleColor.Yellow);

        string? confirmation = ConsoleUi.Prompt("Type YES to confirm:");

        if (!string.Equals(
                confirmation,
                "YES",
                StringComparison.OrdinalIgnoreCase))
        {
            ConsoleUi.Line("  Deletion cancelled.");
            return;
        }

        ShowResult(_recordService.DeleteRecord(record.Id));
    }

    private static void PrintGames(List<BoardGame> games)
    {
        if (games.Count == 0)
        {
            ConsoleUi.Line("  No games found.", ConsoleColor.Yellow);
            return;
        }

        ConsoleUi.Line(
            $"  {games.Count} games found", ConsoleColor.Cyan);

        int width = ConsoleUi.Width;

        if (width < 74)
        {
            foreach (var game in games)
            {
                ConsoleUi.Section($"{game.Id}. {game.Title}");
                ConsoleUi.Line("  " + game.GameCategory.Name);
                ConsoleUi.Line("  " + game.Description, ConsoleColor.White);
            }

            return;
        }

        ConsoleUi.Table(
            new[] { "ID", "Game", "Category", "Description" },
            new[] { 5, 23, 12, width - 53 },
            games.Select(g => new[]
            {
                g.Id.ToString(),
                g.Title,
                g.GameCategory.Name,
                g.Description
            }));
    }

    private static void PrintRecords(List<PlayRecord> records)
    {
        if (records.Count == 0)
        {
            ConsoleUi.Line("  Your diary is empty.", ConsoleColor.Yellow);
            return;
        }

        ConsoleUi.Line(
            $"  {records.Count} play records", ConsoleColor.Cyan);

        if (ConsoleUi.Width < 44)
        {
            foreach (var record in records)
            {
                ConsoleUi.Line(
                    $"  {record.Id}. {record.BoardGame.Title} · " +
                    $"{record.PlayedOn:yyyy-MM-dd}");
            }

            return;
        }

        ConsoleUi.Table(
            new[] { "ID", "Game", "Played on" },
            new[] { 6, Math.Min(42, ConsoleUi.Width - 28), 12 },
            records.Select(r => new[]
            {
                r.Id.ToString(),
                r.BoardGame.Title,
                r.PlayedOn.ToString("yyyy-MM-dd")
            }));
    }

    private static int? ReadId(string prompt)
    {
        while (true)
        {
            string? input = ConsoleUi.Prompt(prompt);

            if (string.IsNullOrEmpty(input))
                return null;

            if (int.TryParse(input, out int id) && id > 0)
                return id;

            ConsoleUi.Result(false, "Enter a positive number.");
        }
    }

    private static DateOnly? ReadDate(DateOnly defaultDate)
    {
        while (true)
        {
            string? input = ConsoleUi.Prompt(
                $"Date (yyyy-MM-dd, default {defaultDate:yyyy-MM-dd}, 0 to cancel):");

            if (input is null or "0")
                return null;

            if (input.Length == 0)
                return defaultDate;

            if (DateOnly.TryParseExact(
                    input,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var date))
                return date;

            ConsoleUi.Result(
                false, "Enter a valid date in yyyy-MM-dd format.");
        }
    }

    private static void ShowResult(
        (bool Success, string Message) result)
    {
        ConsoleUi.Result(result.Success, result.Message);
    }
}