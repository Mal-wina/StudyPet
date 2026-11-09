using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ModuleTaskConfiguration : IEntityTypeConfiguration<ModuleTask>
{
    public void Configure(EntityTypeBuilder<ModuleTask> m)
    {
        m.ToTable("module_tasks");

        m.Property(x => x.Question).HasMaxLength(500);
        m.Property(x => x.Explanation).HasMaxLength(1000);

        m.HasOne(x => x.Module)
         .WithMany(x => x.AllTasks)
         .HasForeignKey(x => x.ModuleId)
         .OnDelete(DeleteBehavior.Cascade);

        m.HasOne(x => x.Difficulty)
         .WithMany(x => x.AllTasks)
         .HasForeignKey(x => x.DifficultyId)
         .OnDelete(DeleteBehavior.Restrict);  // can't delete a difficulty that tasks use

        m.HasQueryFilter(x => x.DeletedAt == null);
    }
}