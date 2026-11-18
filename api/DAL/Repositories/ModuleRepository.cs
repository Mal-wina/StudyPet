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
            return await _db.Modules.OrderBy(m => m.Id).ToListAsync();
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleRepository] Failed when getting all modules with GetAllAsync(), error message: {e}", e.Message);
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
            _logger.LogError("[ModuleRepository] Failed when getting all difficulties with GetAllDifficultiesAsync(), error message: {e}", e.Message);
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
            _logger.LogError("[ModuleRepository] Module FindAsync(id) failed when GetModuleById for ModuleId {ModuleId:0000}, error message: {e}", id, e.Message);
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
            _logger.LogError("[ModuleRepository] something went wrong when fetching module with tasks for ModuleId {ModuleId:0000}, error message: {e}", id, e.Message);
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
            _logger.LogError("[ModuleRepository] Module CountAsync() failed, error message: {e}", e.Message);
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
                _logger.LogError("[ModuleRepository] module not found for the ModuleId {ModuleId:0000}", id);
                return false;
            }

            _db.Modules.Remove(module);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[ModuleRepository] module deletion failed for the ModuleId {ModuleId:0000}, error message: {e}", id, e.Message);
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
            _logger.LogError("[ModuleRepository] Module creation failed for Module {@module}, error message: {e}", module, e.Message);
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
            _logger.LogError("[ModuleRepository] Module Update failed when updating Module with ModuleId {ModuleId:0000}, error message: {e}", module.Id, e.Message);
            return false;
        }
    }
}
