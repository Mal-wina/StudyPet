

using StudyPet.Models;
using StudyPet.Enums;
using Microsoft.EntityFrameworkCore;

namespace StudyPet.DAL.Repositories;

public class AchievementRepository : IAchievementRepository
{

    private readonly StudyPetDbContext _db;

    private readonly ILogger<AchievementRepository> _logger;


    public AchievementRepository(StudyPetDbContext db, ILogger<AchievementRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<bool> AddUserAchievementsAsync(List<UserAchievement> userAchievements)
    {
        try
        {
            _db.UserAchievements.AddRange(userAchievements);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[AchievementRepository] Failed to add {Count} achievements for user with userId {UserId}",
                userAchievements.Count, userAchievements.FirstOrDefault()?.UserId);
            return false;
        }
    }

    public async Task<List<Achievement>?> GetAllAsync()
    {
        try
        {
            return await _db.Achievements.Where(a => a.DeletedAt == null).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[AchievementRepository] Failed when getting all achievements with GetAllAsync()");
            return null;
        }

    }

    public async Task<int?> GetProgressAsync(string userId, AchievementType type)
    {
        try
        {
            switch (type)
            {
                case AchievementType.FeedCount:
                    return await _db.FeedingLog
                        .CountAsync(f => f.Pet.UserId == userId);

                case AchievementType.TasksCompleted:
                    return await _db.TaskAttemptLog
                        .Where(t => t.UserId == userId && t.IsCorrect && t.ModuleTaskId != null)
                        .Select(t => t.ModuleTaskId)
                        .Distinct()
                        .CountAsync();

                case AchievementType.FirstTryCorrect:
                    var firstAttempts = await _db.TaskAttemptLog
                        .Where(t => t.UserId == userId)
                        .GroupBy(t => t.ModuleTaskId)
                        .Select(g => g.OrderBy(t => t.CreatedAt).First())
                        .ToListAsync();
                    return firstAttempts.Count(t => t.IsCorrect);

                case AchievementType.ModulesCompleted:
                    return await _db.Modules
                        .Where(m => m.AllTasks.Any() && m.AllTasks.All(t =>
                        _db.TaskAttemptLog.Any(l =>
                        l.ModuleTaskId == t.Id && l.UserId == userId && l.IsCorrect)))
                        .CountAsync();

                case AchievementType.QuestsClaimed:
                    return await _db.UserQuests
                        .CountAsync(q => q.UserId == userId && q.ClaimedAt != null);

                case AchievementType.PetWeight:
                    var weight = await _db.Pets
                        .Where(p => p.UserId == userId)
                        .Select(p => (int?)p.WeightGrams)
                        .FirstOrDefaultAsync();
                    return weight ?? 0;

                case AchievementType.StreakDays:
                    var streak = await _db.Users
                        .Where(u => u.Id == userId)
                        .Select(u => (int?)u.Streak)
                        .FirstOrDefaultAsync();
                    return streak ?? 0;

                default:
                    return 0;
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[AchievementRepository] Failed to get progress of type {AchievementType} for user with userId {UserId}", type, userId);
            return null;
        }


    }

    public async Task<List<int>?> GetUnlockedAchievementIdsAsync(string userId)
    {
        try
        {
            return await _db.UserAchievements
                .Where(ua => ua.UserId == userId)
                .Select(ua => ua.AchievementId)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[AchievementRepository] Failed when getting unlocked achievements ids for UserId {UserId} with GetUnlockedAchievementIdsAsync()", userId);
            return null;
        }
    }
}