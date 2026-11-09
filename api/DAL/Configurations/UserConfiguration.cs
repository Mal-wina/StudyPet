using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> u)
    {

        u.ToTable("users", t =>
        {
            t.HasCheckConstraint("ck_user_walletNonNegative", "\"Wallet\" >= 0");
            t.HasCheckConstraint("ck_user_streakValid", "\"Streak\" >= 0 AND \"LongestStreak\" >= \"Streak\"");

        });

        u.Property(x => x.Nickname).HasMaxLength(30).IsRequired();

        u.HasIndex(x => x.Nickname).IsUnique();


    }
}