using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class UserRepository : IUserRepository
{
    private readonly StudyPetDbContext _db;
    private readonly ILogger<UserRepository> _logger;

    public UserRepository(StudyPetDbContext db, ILogger<UserRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<User?> GetUserByIdAsync(string id)
    {
        try
        {
            return await _db.Users.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError("[UserRepository] User FindAsync(id) failed when GetUserById for UserId {UserId}, error message: {e}", id, e.Message);
            return null;
        }
    }

    public async Task<User?> GetUserWithPetByIdAsync(string id)
    {
        try
        {
            return await _db.Users
            .Include(u => u.Pet)
            .FirstOrDefaultAsync(u => u.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError("[UserRepository] something went wrong when fetching user with pet for UserId {UserId}, error message: {e}", id, e.Message);
            return null;
        }
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            return await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
        catch (Exception e)
        {
            _logger.LogError("[UserRepository] something went wrong when fetching user by email, error message: {e}", e.Message);
            return null;
        }
    }

    public async Task<bool> UpdateAsync(User user)
    {
        try
        {
            _db.Update(user);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[UserRepository] User Update failed when updating User with UserId {UserId}, error message: {e}", user.Id, e.Message);
            return false;
        }
    }
}
