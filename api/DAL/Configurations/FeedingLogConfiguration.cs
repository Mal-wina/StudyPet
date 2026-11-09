using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FeedingLogConfiguration : IEntityTypeConfiguration<FeedingLog>
{
    public void Configure(EntityTypeBuilder<FeedingLog> f)
    {
        f.ToTable("feeding_log", t =>
        {
            t.HasCheckConstraint("ck_feeding_log_weight_positive", "\"WeightGained\" > 0");
            t.HasCheckConstraint("ck_feeding_log_coins_positive", "\"CoinsSpent\" > 0");
        });




        f.HasOne(x => x.Pet)
        .WithMany(x => x.FeedingLog)
        .HasForeignKey(x => x.PetId);
    }
}