using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TaskAttemptLogConfiguration : IEntityTypeConfiguration<TaskAttemptLog>
{
    public void Configure(EntityTypeBuilder<TaskAttemptLog> t)
    {
        t.ToTable("task_attempt_logs", t =>
            t.HasCheckConstraint("ck_task_attempt_logs_coins_nonnegative", "\"CoinsEarned\" >= 0"));

        t.HasOne(x => x.User)
         .WithMany(x => x.TaskAttempts)
         .HasForeignKey(x => x.UserId)
         .OnDelete(DeleteBehavior.Cascade); 

        t.HasOne(x => x.ModuleTask)
         .WithMany()
         .HasForeignKey(x => x.ModuleTaskId)
         .OnDelete(DeleteBehavior.SetNull);

        t.HasOne(x => x.TaskOption)
         .WithMany(x => x.Attempts)
         .HasForeignKey(x => x.TaskOptionId)
         .OnDelete(DeleteBehavior.SetNull);
    }
}