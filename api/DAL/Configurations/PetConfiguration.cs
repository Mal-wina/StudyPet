using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class PetConfiguration : IEntityTypeConfiguration<Pet>
{
    public void Configure(EntityTypeBuilder<Pet> p)
    {
        p.ToTable("pets", t => t.HasCheckConstraint("ck_pet_weightNonNegative", "\"WeightGrams\" >= 0"));


        p.Property(x => x.PetType)
        .HasConversion<string>()
        .HasMaxLength(20);

        p.HasIndex(x => x.UserId).IsUnique();

        p.HasOne(x => x.User)
        .WithOne(x => x.Pet)
        .HasForeignKey<Pet>(x => x.UserId);
    }
}