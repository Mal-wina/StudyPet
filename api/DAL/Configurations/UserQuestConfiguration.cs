using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserQuestConfiguration : IEntityTypeConfiguration<UserQuest>
{
    public void Configure(EntityTypeBuilder<UserQuest> u)
    {
        u.ToTable("user_quests", t =>
        {
            t.HasCheckConstraint("ck_user_quests_progress_nonnegative", "\"Progress\" >= 0");
            t.HasCheckConstraint("ck_user_quests_claim_needs_completion",
                "\"ClaimedAt\" IS NULL OR \"CompletedAt\" IS NOT NULL");
        });

        u.HasIndex(x => new { x.UserId, x.DailyQuestId }).IsUnique();

        u.HasOne(x => x.User)
        .WithMany(x => x.Quests)
        .HasForeignKey(x => x.UserId);

        u.HasOne(x => x.DailyQuest)
        .WithMany(x => x.UserQuests)
        .HasForeignKey(x => x.DailyQuestId);


    }
}