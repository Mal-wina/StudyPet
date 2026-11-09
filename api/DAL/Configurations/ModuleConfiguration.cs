using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ModuleConfiguration : IEntityTypeConfiguration<Module>
{
    public void Configure(EntityTypeBuilder<Module> m)
    {
        m.ToTable("modules");

        m.HasIndex(x => x.Name)
        .IsUnique();

        m.Property(x => x.Name).HasMaxLength(100);
        m.Property(x => x.Description).HasMaxLength(1000);

        m.HasQueryFilter(x => x.DeletedAt == null);   // soft deleted modules hidden
    }
}