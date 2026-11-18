using BasicStudyPet.Models;
using BasicStudyPet.Enums;

namespace BasicStudyPet.DAL.Repositories;

public interface IQuestRepository
{

    Task<List<DailyQuest>?> GetDailyQuestsForDateAsync(DateOnly date);

    Task<bool> AddDailyQuestsAsync(List<DailyQuest> dailyQuests);

    Task<List<Quest>?> GetActiveQuestsAsync();

    Task<bool> AddUserQuestsAsync(List<UserQuest> userQuests);

    Task<List<UserQuest>?> GetUserQuestsForDateAsync(string userId, DateOnly date);

    Task<List<UserQuest>?> GetOpenUserQuestsByTypeAsync(string userId, QuestType questType, DateOnly date);

    Task<UserQuest?> GetUserQuestAsync(int userQuestId, string userId);

    Task<bool> SaveQuestChangesAsync();



}