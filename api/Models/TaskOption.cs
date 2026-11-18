namespace BasicStudyPet.Models;

public class TaskOption
{
    public int Id { get; set; }

    public int ModuleTaskId { get; set; }

    public ModuleTask ModuleTask { get; set; } = null!;

    public string Text { get; set; } = "";

    public bool IsCorrect { get; set; }

    public DateTime? DeletedAt { get; set; }

    public List<TaskAttemptLog> Attempts { get; set; } = [];

}