

using StudyPet.Models;

namespace StudyPet.DAL.Repositories;

public interface IAchievementRepository
{

    Task<List<Achievement>?> GetAllAsync();
    Task<List<int>?> GetUnlockedAchievementIdsAsync(string userId);

}