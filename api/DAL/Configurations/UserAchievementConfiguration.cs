using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserAchievementConfiguration : IEntityTypeConfiguration<UserAchievement>
{
    public void Configure(EntityTypeBuilder<UserAchievement> u)
    {
        u.ToTable("user_achievements");


        u.HasIndex(x => new { x.UserId, x.AchievementId }).IsUnique();

        u.HasOne(x => x.Achievement)
        .WithMany(x => x.EarnedBy)
        .HasForeignKey(x => x.AchievementId);

        u.HasOne(x => x.User)
        .WithMany(x => x.Achievements)
        .HasForeignKey(x => x.UserId);



    }
}