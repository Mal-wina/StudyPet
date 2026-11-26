using StudyPet.Enums;

namespace StudyPet.DTOs;

public class AchievementsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public AchievementType AchievementType { get; set; }
    public int TargetValue { get; set; }
    public string ImgUrl { get; set; } = "";
    public bool IsUnlocked { get; set; }
}