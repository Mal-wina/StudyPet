using BasicStudyPet.Models;

namespace BasicStudyPet.DAL.Repositories;


public interface IModuleRepository
{

    Task<List<Difficulty>?> GetAllDifficultiesAsync();
    Task<List<Module>?> GetAllAsync();

    Task<Module?> GetModuleByIdAsync(int id);
    Task<Module?> GetModuleWithTasksByIdAsync(int id);
    Task<int?> CountAsync();
    Task<bool> DeleteAsync(int id);
    Task<bool> CreateAsync(Module module);
    Task<bool> UpdateAsync(Module module);
    Task<int?> CountCompletedModulesAsync(string userId);

}
