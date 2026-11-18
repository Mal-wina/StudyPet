using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class LeaderboardRepository : ILeaderboardRepository
{
    private readonly StudyPetDbContext _db;
    private readonly ILogger<LeaderboardRepository> _logger;

    public LeaderboardRepository(StudyPetDbContext db, ILogger<LeaderboardRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<int?> CountStudentPetsAsync()
    {
        try
        {
            return await StudentPets().CountAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[LeaderboardRepository] CountAsync() failed when CountStudentPetsAsync");
            return null;
        }
    }

    public async Task<List<Pet>?> GetStudentPetsPageAsync(int page, int pageSize)
    {
        try
        {
            return await StudentPets()
            .OrderByDescending(p => p.WeightGrams)
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[LeaderboardRepository] ToListAsync() failed when GetStudentPetsPageAsync for page {Page}", page);
            return null;
        }
    }

    private IQueryable<Pet> StudentPets()
    {
        var adminRoleId = _db.Roles.Where(r => r.Name == "Admin").Select(r => r.Id);

        return _db.Pets.Include(p => p.User).Where(p => !_db
            .UserRoles.Any(ur => ur.UserId == p.UserId && adminRoleId.Contains(ur.RoleId)));
    }
}
