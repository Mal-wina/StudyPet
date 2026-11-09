using BasicStudyPet.Models;
using Microsoft.AspNetCore.Identity;

namespace BasicStudyPet.DAL;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        UserManager<User> users,
        RoleManager<IdentityRole> roles)
    {
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roles.RoleExistsAsync(role))
                await EnsureSucceeded(roles.CreateAsync(new IdentityRole(role)));
        }

        foreach (var account in new[]
        {
            (Email: "admin@gmail.com", Nickname: "Admin", Password: "Admin@123", Role: "Admin"),
            (Email: "user@gmail.com", Nickname: "Student", Password: "User@123", Role: "User")
        })
        {
            var user = await users.FindByEmailAsync(account.Email);

            if (user is null)
            {
                user = new User
                {
                    UserName = account.Email,
                    Nickname = account.Nickname,
                    Email = account.Email,
                    EmailConfirmed = true,
                    ProfilePicture = account.Role == "Admin" ? "profile-picture-1.webp" : ""
                };

                await EnsureSucceeded(users.CreateAsync(user, account.Password));
            }

            if (account.Email == "user@gmail.com")
            {
                user.ProfilePicture = "profile-picture-2.webp";
                await EnsureSucceeded(users.UpdateAsync(user));
            }

            if (!await users.IsInRoleAsync(user, account.Role))
                await EnsureSucceeded(users.AddToRoleAsync(user, account.Role));
        
        }
    }
    private static async Task EnsureSucceeded(Task<IdentityResult> resultTask)
    {
        var result = await resultTask;
        if (!result.Succeeded)
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(error => error.Description)));
    }
}