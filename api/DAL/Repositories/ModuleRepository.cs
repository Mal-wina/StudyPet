using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class ModuleRepository : IModuleRepository
{
    private readonly StudyPetDbContext _db;
    private readonly ILogger<ModuleRepository> _logger;

    public ModuleRepository(StudyPetDbContext db, ILogger<ModuleRepository> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<Module>?> GetAllAsync()
    {
        try
        {
            return await _db.Modules
                .Where(m => m.DeletedAt == null)
                .OrderBy(m => m.Id)
                .ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Failed when getting all modules with GetAllAsync()");
            return null;
        }
    }

    public async Task<List<Difficulty>?> GetAllDifficultiesAsync()
    {
        try
        {
            return await _db.Difficulties.ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Failed when getting all difficulties with GetAllDifficultiesAsync()");
            return null;
        }

    }

    public async Task<Module?> GetModuleByIdAsync(int id)
    {
        try
        {
            return await _db.Modules.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Module FindAsync(id) failed when GetModuleById for ModuleId {ModuleId}", id);
            return null;
        }
    }

    public async Task<Module?> GetModuleWithTasksByIdAsync(int id)
    {
        try
        {
            return await _db.Modules
            .Include(m => m.AllTasks)
            .ThenInclude(t => t.Options)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] something went wrong when fetching module with tasks for ModuleId {ModuleId}", id);
            return null;
        }
    }

    public async Task<int?> CountAsync()
    {
        try
        {
            return await _db.Modules.CountAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Module CountAsync() failed");
            return null;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            var module = await _db.Modules.FindAsync(id);
            if (module == null)
            {
                _logger.LogError("[ModuleRepository] module not found for the ModuleId {ModuleId}", id);
                return false;
            }

            _db.Modules.Remove(module);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] module deletion failed for the ModuleId {ModuleId}", id);
            return false;
        }
    }

    public async Task<bool> CreateAsync(Module module)
    {
        try
        {
            _db.Modules.Add(module);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Module creation failed for Module {@module}", module);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(Module module)
    {
        try
        {
            _db.Modules.Update(module);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Module Update failed when updating Module with ModuleId {ModuleId}", module.Id);
            return false;
        }
    }

    public async Task<int?> CountCompletedModulesAsync(string userId)
    {
        try
        {
            return await _db.Modules.CountAsync(m =>
                m.AllTasks.Any() &&
                m.AllTasks.All(t =>
                    _db.TaskAttemptLog.Any(a =>
                        a.UserId == userId &&
                        a.IsCorrect &&
                        a.ModuleTaskId == t.Id)));
        }
        catch (Exception e)
        {
            _logger.LogError(e, "[ModuleRepository] Failed to count completed modules for user with UserId {UserId}", userId);
            return null;
        }
    }
}
