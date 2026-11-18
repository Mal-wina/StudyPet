

using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class QuestRepository : IQuestRepository
{

    private readonly ILogger<QuestRepository> _logger;

    private readonly StudyPetDbContext _db;

    public QuestRepository(ILogger<QuestRepository> logger, StudyPetDbContext db)
    {
        _logger = logger;
        _db = db;
    }
    public async Task<List<DailyQuest>?> GetDailyQuestsForDateAsync(DateOnly date)
    {
        try
        {
            return await _db.DailyQuests
                .Include(d => d.Quest)
                .Where(d => d.Date == date)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to get daily quests for Date {Date}", date);
            return null;
        }
    }

    public async Task<bool> AddDailyQuestsAsync(List<DailyQuest> dailyQuests)
    {
        try
        {
            _db.DailyQuests.AddRange(dailyQuests);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to add {Count} daily quests", dailyQuests.Count);
            return false;
        }
    }

    public async Task<List<Quest>?> GetActiveQuestsAsync()
    {
        try
        {
            return await _db.Quests
                .Where(q => q.IsActive)
                .ToListAsync();

        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to get active quests");
            return null;
        }
    }
    public async Task<bool> AddUserQuestsAsync(List<UserQuest> userQuests)
    {
        try
        {
            _db.UserQuests.AddRange(userQuests);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to add {Count} user quests for UserId {UserId}",
                userQuests.Count, userQuests.FirstOrDefault()?.UserId);
            return false;
        }
    }

    public async Task<List<UserQuest>?> GetUserQuestsForDateAsync(string userId, DateOnly date)
    {
        try
        {
            return await _db.UserQuests
            .Include(uq => uq.DailyQuest)
                .ThenInclude(d => d.Quest)
            .Where(uq => uq.UserId == userId && uq.DailyQuest.Date == date)
            .ToListAsync();

        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to get quests for user with userId {UserId}", userId);
            return null;
        }
    }

    public async Task<List<UserQuest>?> GetOpenUserQuestsByTypeAsync(string userId, QuestType questType, DateOnly date)
    {

        try
        {
            return await _db.UserQuests
            .Include(uq => uq.DailyQuest)
                .ThenInclude(dq => dq.Quest)
            .Where(uq => uq.UserId == userId
                && uq.DailyQuest.Quest.QuestType == questType
                && uq.DailyQuest.Date == date
                && uq.CompletedAt == null)
            .ToListAsync();

        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to get open quests for type {QuestType} with userId {UserId}", questType, userId);
            return null;
        }
    }

    public async Task<UserQuest?> GetUserQuestAsync(int userQuestId, string userId)
    {
        try
        {
            return await _db.UserQuests
                .Include(uq => uq.DailyQuest)
                    .ThenInclude(dq => dq.Quest)
                .FirstOrDefaultAsync(uq => uq.Id == userQuestId && uq.UserId == userId);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to get quest with userQuestId {UserQuestId} for user with userId {UserId}", userQuestId, userId);
            return null;
        }
    }

    public async Task<bool> SaveQuestChangesAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[QuestRepository] Failed to save quest changes");
            return false;
        }
    }
}