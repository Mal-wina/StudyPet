namespace BasicStudyPet.Models;


public class UserQuest
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";

    public int DailyQuestId { get; set; }

    public int Progress { get; set; }


    public DateTime? CompletedAt { get; set; }

    public DateTime? ClaimedAt { get; set; }


    public User User { get; set; } = null!;
    
    public DailyQuest DailyQuest { get; set; } = null!;




}