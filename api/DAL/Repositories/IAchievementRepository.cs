

using StudyPet.Models;
using StudyPet.Enums;

namespace StudyPet.DAL.Repositories;

public interface IAchievementRepository
{

    Task<List<Achievement>?> GetAllAsync();
    Task<List<int>?> GetUnlockedAchievementIdsAsync(string userId);

    Task<int?> GetProgressAsync(string userId, AchievementType type);
    Task<bool> AddUserAchievementsAsync(List<UserAchievement> userAchievements);

}