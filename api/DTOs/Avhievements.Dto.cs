using BasicStudyPet.Enums;

namespace BasicStudyPet.DTOs;

public class AchievementDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public AchievementType AchievementType { get; set; }
    public int TargetValue { get; set; }
    public string ImgUrl { get; set; } = "";
    public bool IsUnlocked { get; set; }
}