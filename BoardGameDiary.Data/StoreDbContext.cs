using BoardGameDiary.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace BoardGameDiary.Data;

public class StoreDbContext : DbContext
{
    
    public StoreDbContext()
    {
    }
    
    public StoreDbContext(DbContextOptions<StoreDbContext> options)
        : base(options)
    {
    }

    // Navigation properties
    public DbSet<User> Users => Set<User>();
    public DbSet<GameCategory> GameCategories => Set<GameCategory>();
    public DbSet<BoardGame> BoardGames => Set<BoardGame>();
    public DbSet<PlayRecord> PlayRecords => Set<PlayRecord>();
    
    // Model configurations
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(StoreDbContext).Assembly);
    }
}