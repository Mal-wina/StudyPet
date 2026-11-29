
using StudyPet.Models;

namespace StudyPet.DAL.Repositories;

public interface IModuleTaskRepository
{

    Task<ModuleTask?> GetTaskByIdAsync(int id);

    Task<ModuleTask?> GetTaskWithOptionsAsync(int id);

    Task<TaskOption?> GetOptionWithTaskAsync(int taskId, int optionId);

    Task<List<int>> GetAllModuleTaskIdsAsync(int moduleId);

    Task<bool> CreateAsync(ModuleTask moduleTask);

    Task<bool> UpdateAsync(ModuleTask moduleTask);

    Task<bool> DeleteModuleTaskAsync(int id);

    Task<bool> SortOrderExistsAsync(int moduleId, int sortOrder, int? excludeId = null);

}