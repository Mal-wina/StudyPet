using StudyPet.Models;

namespace StudyPet.DAL.Repositories;


public interface ILeaderboardRepository
{
    Task<int?> CountStudentPetsAsync();
    Task<List<Pet>?> GetStudentPetsPageAsync(int page, int pageSize);

}
