namespace StudyPet.DTOs;

public class UserQuestDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string IconUrl { get; set; } = "";
    public int Progress { get; set; }
    public int TargetValue { get; set; }
    public int CointsGranted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? ClaimedAt { get; set; }
}