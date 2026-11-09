using BasicStudyPet.Models;
using Microsoft.EntityFrameworkCore;

namespace BasicStudyPet.DAL.Repositories;

public class TaskAttemptLogRepository : ITaskAttemptLogRepository
{

    private readonly StudyPetDbContext _db;
    private readonly ILogger<TaskAttemptLogRepository> _logger;

    public TaskAttemptLogRepository(StudyPetDbContext db, ILogger<TaskAttemptLogRepository> logger)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<bool> AlreadySolvedAsync(string userId, int taskId)
    {
        try
        {
            var alreadySolved = await _db.TaskAttemptLog
                .AnyAsync(a => a.UserId == userId && a.ModuleTaskId == taskId && a.IsCorrect);

            if (alreadySolved)
            {
                return true;
            }
            return false;

        }
        catch (Exception e)
        {
            _logger.LogError("[TaskAttemptLogRepository] Failed when checking if tasks is already solved for taskId {taskId:0000}, error message: {e}", taskId, e.Message);
            return false;
        }


    }

    public async Task<bool> CreateAsync(TaskAttemptLog taskAttemptLog)
    {
        try
        {
            _db.Add(taskAttemptLog);
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError("[TaskAttemptLogRepository] TaskAttemptLog creation failed for TaskAttempt {@taskAttemptLog}, error message: {e}", taskAttemptLog, e.Message);
            return false;
        }

    }

    public async Task<bool> HasEarlierAttemptsAsync(string userId, int taskId)
    {
        try
        {
            var hasEarlierAttempts = await _db.TaskAttemptLog
                .AnyAsync(a => a.UserId == userId && a.ModuleTaskId == taskId);

            if (hasEarlierAttempts)
            {
                return true;
            }
            return false;

        }
        catch (Exception e)
        {
            _logger.LogError("[TaskAttemptLogRepository] Failed when checking if tasks is already attempted for taskId {taskId:0000}, error message: {e}", taskId, e.Message);
            return false;
        }
    }

    public async Task<int?> SolvedOnceAsync(string userId, List<int> taskIds)
    {
        try
        {
            return await _db.TaskAttemptLog
            .Where(a => a.UserId == userId
                     && a.IsCorrect
                     && a.ModuleTaskId != null
                     && taskIds.Contains(a.ModuleTaskId.Value))
            .Select(a => a.ModuleTaskId)
            .Distinct()
            .CountAsync();

        }
        catch (Exception e)
        {
            _logger.LogError("[TaskAttemptLogRepository] Failed when fetching all tasks solved at least once by current user, error message: {e}", e.Message);
            return null;
        }
    }
}