namespace StudyPet.Models;

using StudyPet.Enums;

public class Quest
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string IconUrl { get; set; } = "";
    public int CoinsGranted { get; set; }
    public int TargetValue { get; set; }
    public QuestType QuestType { get; set; }
    public bool IsActive { get; set; } = true;

    public List<DailyQuest> DailyQuests { get; set; } = [];
}