namespace BasicStudyPet.Models;

public class TaskAttemptLog
{

    public int Id { get; set; }

    public string UserId { get; set; } = "";

    public User User { get; set; } = null!;

    public int? ModuleTaskId { get; set; }

    public ModuleTask? ModuleTask { get; set; }

    public int? TaskOptionId { get; set; }

    public TaskOption? TaskOption { get; set; }

    public bool IsCorrect { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CoinsEarned { get; set; }

}