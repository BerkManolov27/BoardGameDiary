using BoardGameDiary.Services;

namespace BoardGameDiary.UI;

public class ConsoleMenu
{
    private readonly AuthService _authService = new();

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n=== Board Game Diary ===");

            if (_authService.IsLoggedIn)
            {
                Console.WriteLine(
                    $"Welcome, {_authService.CurrentUsername}!");

                Console.WriteLine("3. Logout");
            }
            else
            {
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
            }

            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1" when !_authService.IsLoggedIn:
                    Register();
                    break;

                case "2" when !_authService.IsLoggedIn:
                    Login();
                    break;

                case "3" when _authService.IsLoggedIn:
                    Console.WriteLine(
                        _authService.Logout().Message);
                    break;

                case "0":
                case null:
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void Register()
    {
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? "";

        Console.Write("Password: ");
        string password = Console.ReadLine() ?? "";

        Console.Write("Confirm password: ");
        string confirmPassword = Console.ReadLine() ?? "";

        var result = _authService.Register(
            username, password, confirmPassword);

        Console.WriteLine(result.Message);
    }

    private void Login()
    {
        Console.Write("Username: ");
        string username = Console.ReadLine() ?? "";

        Console.Write("Password: ");
        string password = Console.ReadLine() ?? "";

        var result = _authService.Login(username, password);

        Console.WriteLine(result.Message);
    }
}