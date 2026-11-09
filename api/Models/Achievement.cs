namespace BasicStudyPet.Models;

using BasicStudyPet.Enums;

public class Achievement
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public AchievementType AchievementType { get; set; }
    public int TargetValue { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string ImgUrl { get; set; } = "";

    public List<UserAchievement> EarnedBy { get; set; } = [];
}