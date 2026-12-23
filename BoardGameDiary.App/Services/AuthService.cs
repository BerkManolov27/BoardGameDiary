using BoardGameDiary.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BoardGameDiary.Services;

public class AuthService
{
    // Dependencies
    private readonly StoreDbContextFactory _factory = new();
    private readonly PasswordHasher<User> _passwordHasher = new();
    
    public int? CurrentUserId { get; private set; }

    public string? CurrentUsername { get; private set; }

    public bool IsLoggedIn => CurrentUserId.HasValue;
    
    // Methods
    public (bool Success, string Message) Register(
        string username,
        string password,
        string confirmPassword)
    {
        username = username.Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            return (false, "Username is required.");
        }

        if (username.Length > 50)
        {
            return (false, "Username is too long.");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            return (false, "Password is required.");
        }

        if (password.Length < 8)
        {
            return (false, "Password must be at least 8 characters.");
        }

        if (password != confirmPassword)
        {
            return (false, "Passwords do not match.");
        }

        using var db = _factory.CreateDbContext(
            Array.Empty<string>());

        if (db.Users.Any(u => u.Username == username))
        {
            return (false, "Username already exists.");
        }

        var user = new User
        {
            Username = username
        };

        user.PasswordHash =
            _passwordHasher.HashPassword(user, password);

        db.Users.Add(user);

        try
        {
            db.SaveChanges();
            return (true, "Registration successful.");
        }
        catch (DbUpdateException)
        {
            return (false, "Registration failed.");
        }
    }
    
    // Methods
    public (bool Success, string Message) Login(
        string username,
        string password)
    {
        if (IsLoggedIn)
        {
            return (false, "Please log out first.");
        }

        username = username.Trim();

        if (string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            return (false, "Username and password are required.");
        }

        using var db = _factory.CreateDbContext(
            Array.Empty<string>());

        var user = db.Users.SingleOrDefault(
            u => u.Username == username);

        if (user == null)
        {
            return (false, "Invalid username or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            password);

        if (result == PasswordVerificationResult.Failed)
        {
            return (false, "Invalid username or password.");
        }

        CurrentUserId = user.Id;
        CurrentUsername = user.Username;

        return (true, "Login successful.");
    }
    
    public (bool Success, string Message) Logout()
    {
        if (!IsLoggedIn)
        {
            return (false, "You are not logged in.");
        }

        CurrentUserId = null;
        CurrentUsername = null;

        return (true, "Logout successful.");
    }
}