using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class QuestConfiguration : IEntityTypeConfiguration<Quest>
{
    public void Configure(EntityTypeBuilder<Quest> q)
    {
        q.ToTable("quests", t =>
        {
            t.HasCheckConstraint("ck_targetValue_positive", "\"TargetValue\" > 0");
            t.HasCheckConstraint("ck_coinsGranted_positive", "\"CoinsGranted\" > 0");

        });

        q.Property(x => x.Name).HasMaxLength(100);

        q.Property(x => x.QuestType).HasConversion<string>().HasMaxLength(30);



    }
}