using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class DailyQuestConfiguration : IEntityTypeConfiguration<DailyQuest>
{
    public void Configure(EntityTypeBuilder<DailyQuest> d)
    {
        d.ToTable("daily_quests");

        d.HasIndex(x => new { x.Date, x.QuestId }).IsUnique();

        d.HasOne(x => x.Quest)
        .WithMany(x => x.DailyQuests)
        .HasForeignKey(x => x.QuestId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}