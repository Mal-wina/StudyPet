
using BasicStudyPet.Models;

namespace BasicStudyPet.DAL.Repositories;

public interface ITaskAttemptLogRepository
{

    public Task<int?> SolvedOnceAsync(string userId, List<int> taskIds);

    public Task<bool> CreateAsync(TaskAttemptLog taskAttemptLog);

    public Task<bool> HasEarlierAttemptsAsync(string userId, int taskId);

    public Task<bool> AlreadySolvedAsync(string userId, int taskId);

}