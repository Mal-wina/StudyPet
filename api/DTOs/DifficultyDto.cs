using StudyPet.Enums;

namespace StudyPet.DTOs;

public class DifficultyDto
{
    public int Id { get; set; }
    public DifficultyLevel DifficultyLevel { get; set; }
    public int CoinsGranted { get; set; }
}