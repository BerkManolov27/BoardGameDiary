using BoardGameDiary.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BoardGameDiary.Data.Configurations;

public class GameCategoryConfiguration
    : IEntityTypeConfiguration<GameCategory>
{
    // Seed data
    public void Configure(EntityTypeBuilder<GameCategory> builder)
    {
        builder.HasData(
            new GameCategory { Id = 1, Name = "Strategy" },
            new GameCategory { Id = 2, Name = "Family" },
            new GameCategory { Id = 3, Name = "Party" }
        );
    }
}