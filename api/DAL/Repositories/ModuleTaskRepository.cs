
using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class ModuleTaskRepository : IModuleTaskRepository
{

    private readonly StudyPetDbContext _db;
    private readonly ILogger<ModuleTaskRepository> _logger;

    public ModuleTaskRepository(StudyPetDbContext db, ILogger<ModuleTaskRepository> logger)
    {
        _logger = logger;
        _db = db;
    }


    public async Task<ModuleTask?> GetTaskByIdAsync(int id)
    {
        try
        {
            return await _db.ModuleTasks.FindAsync(id);
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask FindAsync(id) failed when GetModuleTaskByIdAsync for ModuleTaskId {ModuleTaskId:0000}, error message: {e}", id, e.Message);
            return null;
        }
    }

    public async Task<TaskOption?> GetOptionWithTaskAsync(int taskId, int optionId)
    {
        try
        {
            var option = await _db.TaskOptions
            .Include(o => o.ModuleTask)
            .ThenInclude(t => t.Difficulty)
            .FirstOrDefaultAsync(o => o.Id == optionId && o.ModuleTaskId == taskId);

            return option;

        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask GetOptionWithTaskAsync failed for ModuleTaskId {ModuleTaskId:0000}, OptionId {OptionId:0000}, error message: {e}", taskId, optionId, e.Message);
            return null;
        }
    }

    public async Task<ModuleTask?> GetTaskWithOptionsAsync(int id)
    {
        try
        {
            var task = await _db.ModuleTasks
            .Include(t => t.Options)
            .FirstOrDefaultAsync(i => i.Id == id);

            return task;
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask GetTaskWithOptionsAsync(id) failed for ModuleTaskId {ModuleTaskId:0000}, error message: {e}", id, e.Message);
            return null;
        }
    }

    public async Task<List<int>> GetAllModuleTaskIdsAsync(int moduleId)
    {
        try
        {
            return await _db.ModuleTasks
            .Where(t => t.ModuleId == moduleId)
            .Select(t => t.Id)
            .ToListAsync();

        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask GetAllModuleTaskIdsAsync(moduleId) failed for moduleId {ModuleId:0000}, error message: {e}", moduleId, e.Message);
            return new List<int>();
        }

    }

    public async Task<bool> DeleteModuleTaskAsync(int id)
    {
        try
        {
            var moduleTask = await _db.ModuleTasks.FindAsync(id);
            if (moduleTask == null)
            {
                _logger.LogError("[ModuleTaskRepository] moduleTask not found for the ModuleTaskId {ModuleTaskId:0000}", id);
                return false;
            }

            _db.ModuleTasks.Remove(moduleTask);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] moduleTask deletion failed for the moduleTaskId {moduleTaskId:0000}, error message: {e}", id, e.Message);
            return false;
        }
    }

    public async Task<bool> CreateAsync(ModuleTask moduleTask)
    {
        try
        {
            _db.Add(moduleTask);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] ModuleTask creation failed for ModuleTask {@moduleTask}, error message: {e}", moduleTask, e.Message);
            return false;
        }

    }

    public async Task<bool> UpdateAsync(ModuleTask moduleTask)
    {
        try
        {
            _db.Update(moduleTask);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleTaskRepository] Failed when updating ModuleTask with ModuleTaskId {@moduleTask}, error message: {e}", moduleTask, e.Message);
            return false;
        }

    }


}