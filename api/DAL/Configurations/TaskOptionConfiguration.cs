using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class TaskOptionConfiguration : IEntityTypeConfiguration<TaskOption>
{
    public void Configure(EntityTypeBuilder<TaskOption> t)
    {
        t.ToTable("task_options");

        t.Property(x => x.Text).HasMaxLength(500);

        t.HasOne(x => x.ModuleTask)
         .WithMany(x => x.Options)
         .HasForeignKey(x => x.ModuleTaskId)
         .OnDelete(DeleteBehavior.Cascade);


        t.HasQueryFilter(x => x.DeletedAt == null);
    }
}