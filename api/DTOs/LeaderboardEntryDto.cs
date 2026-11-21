using StudyPet.Enums;

namespace StudyPet.DTOs;

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public string PetName { get; set; } = "";
    public PetType PetType { get; set; }
    public int WeightGrams { get; set; }
    public string OwnerNickname { get; set; } = "";
}