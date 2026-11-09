using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BasicStudyPet.Enums;

public class DifficultyConfiguration : IEntityTypeConfiguration<Difficulty>
{
    public void Configure(EntityTypeBuilder<Difficulty> d)
    {
        d.ToTable("difficulties", t =>
            t.HasCheckConstraint("ck_difficulties_coins_multiple_of_3",
                "\"CoinsGranted\" > 0 AND \"CoinsGranted\" % 3 = 0"));

        d.Property(x => x.DifficultyLevel).HasConversion<string>().HasMaxLength(20);

        d.HasIndex(x => x.DifficultyLevel).IsUnique();

        d.HasData(
            new Difficulty { Id = 1, DifficultyLevel = DifficultyLevel.Easy, CoinsGranted = 9 },
            new Difficulty { Id = 2, DifficultyLevel = DifficultyLevel.Medium, CoinsGranted = 15 },
            new Difficulty { Id = 3, DifficultyLevel = DifficultyLevel.Hard, CoinsGranted = 24 });
    }
}