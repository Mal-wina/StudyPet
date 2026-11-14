using BasicStudyPet.DAL;
using BasicStudyPet.Enums;
using BasicStudyPet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;


namespace BasicStudyPet.Services;

public class QuestService
{
    private readonly StudyPetDbContext _context;
    private readonly ILogger<QuestService> _logger;

    public QuestService(StudyPetDbContext context, ILogger<QuestService> logger)
    {
        _context = context;
        _logger = logger;
    }
    public async Task<List<DailyQuest>> GetTodaysDailyQuests()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var daily = await _context.DailyQuests
        .Include(d => d.Quest)
        .Where(d => d.Date == today)
        .ToListAsync();

        if (!daily.Any())
        {
            var picks = await _context.Quests
                .Where(q => q.IsActive)
                .ToListAsync();

            daily = picks.OrderBy(_ => Random.Shared.Next()).Take(2)
            .Select(q => new DailyQuest {QuestId = q.Id, Date = today, Quest = q})
            .ToList();

            _context.DailyQuests.AddRange(daily);
            await _context.SaveChangesAsync();
        }
        return daily;
    }

    public async Task<List<UserQuest>> GetTodaysUserQuests(string userId)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        var existing = await _context.UserQuests
        .Include(uq => uq.DailyQuest)
            .ThenInclude(d => d.Quest)
        .Where(uq => uq.UserId == userId && uq.DailyQuest.Date == today)
        .ToListAsync();

        if(existing.Any())
            return existing;

        var todaysQuests = await GetTodaysDailyQuests();

        var userQuests = todaysQuests.Select(q => new UserQuest
        {
            UserId = userId,
            DailyQuestId = q.Id,
            DailyQuest = q,
            Progress = 0,
            CompletedAt = null,
            ClaimedAt = null

        }).ToList();

        _context.UserQuests.AddRange(userQuests);
        await _context.SaveChangesAsync();

        //redundant?
        //foreach(var uq in userQuests)
        //    uq.DailyQuest = todaysQuests.First(q => q.Id == uq.Id);

        return userQuests;

    }

    public async Task RecordProgress(string userId, QuestType questType, int amount)
    {
        
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var user = await _context.Users
        .Where(u => u.Id == userId)
        .FirstOrDefaultAsync();

        var updatedQuests = await _context.UserQuests
        .Include(uq => uq.DailyQuest)
            .ThenInclude(uq => uq.Quest)
        .Where(uq => uq.UserId == userId 
            && uq.DailyQuest.Quest.QuestType == questType
            && uq.DailyQuest.Date == today
            && uq.CompletedAt == null)
        .ToListAsync();

        foreach(var quest in updatedQuests)
        {
            var target = quest.DailyQuest.Quest.TargetValue;
            quest.Progress = Math.Min(quest.Progress + amount, target);

            if (quest.Progress >= target)
            {
                quest.CompletedAt = DateTime.UtcNow;
        
            }

        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> ClaimQuest(string userId, int userQuestId)
    {
        var userQuest = await _context.UserQuests
        .Include(uq => uq.DailyQuest)
            .ThenInclude(dq => dq.Quest)
        .FirstOrDefaultAsync(uq => uq.Id == userQuestId && uq.UserId == userId);

        //checks
        if(userQuest == null)
            return false;
        if(userQuest.CompletedAt == null)
            return false;
        if(userQuest.ClaimedAt != null)
            return false;

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return false;
        
        userQuest.ClaimedAt = DateTime.UtcNow;
        user.Wallet += userQuest.DailyQuest.Quest.CoinsGranted;

        await _context.SaveChangesAsync();
        return true;
    }
}