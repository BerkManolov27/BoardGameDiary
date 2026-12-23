using BoardGameDiary.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardGameDiary.Data.Configurations;

public class BoardGameConfiguration
    : IEntityTypeConfiguration<BoardGame>
{
    public void Configure(EntityTypeBuilder<BoardGame> builder)
    {
        builder.HasData(
            new BoardGame
            {
                Id = 1,
                Title = "Chess",
                Description = "A classic strategy game.",
                GameCategoryId = 1
            },
            new BoardGame
            {
                Id = 2,
                Title = "Catan",
                Description = "Build settlements and trade resources.",
                GameCategoryId = 1
            },
            new BoardGame
            {
                Id = 3,
                Title = "Risk",
                Description = "A game of strategy and conquest.",
                GameCategoryId = 1
            },
            new BoardGame
            {
                Id = 4,
                Title = "Monopoly",
                Description = "Buy properties and manage money.",
                GameCategoryId = 2
            },
            new BoardGame
            {
                Id = 5,
                Title = "Carcassonne",
                Description = "Build cities, roads and fields.",
                GameCategoryId = 2
            },
            new BoardGame
            {
                Id = 6,
                Title = "Ticket to Ride",
                Description = "Connect cities using railway routes.",
                GameCategoryId = 2
            },
            new BoardGame
            {
                Id = 7,
                Title = "Azul",
                Description = "Create colorful tile patterns.",
                GameCategoryId = 2
            },
            new BoardGame
            {
                Id = 8,
                Title = "Codenames",
                Description = "Discover words using team clues.",
                GameCategoryId = 3
            },
            new BoardGame
            {
                Id = 9,
                Title = "Dixit",
                Description = "An imaginative storytelling game.",
                GameCategoryId = 3
            },
            new BoardGame
            {
                Id = 10,
                Title = "Dobble",
                Description = "Find matching symbols quickly.",
                GameCategoryId = 3
            }
        );
    }
}