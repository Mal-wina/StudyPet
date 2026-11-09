using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AchievementConfiguration : IEntityTypeConfiguration<Achievement>
{
    public void Configure(EntityTypeBuilder<Achievement> a)
    {
        a.ToTable("achievements", t =>
            t.HasCheckConstraint("ck_achievement_targetPositive", "\"TargetValue\" > 0"));

        a.HasIndex(x => x.Name).IsUnique();

        a.Property(x => x.Name).HasMaxLength(30);
        a.Property(x => x.Description).HasMaxLength(100);

        a.Property(x => x.AchievementType).HasConversion<string>().HasMaxLength(20);

    }
}