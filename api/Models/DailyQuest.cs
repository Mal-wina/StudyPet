namespace BasicStudyPet.Models;


public class DailyQuest
{
    public int Id { get; set; }
    public int QuestId { get; set; }

    public Quest Quest { get; set; } = null!;
    public DateOnly Date { get; set; }


    public List<UserQuest> UserQuests { get; set; } = [];


}