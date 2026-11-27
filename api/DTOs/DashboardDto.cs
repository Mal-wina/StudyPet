using StudyPet.Models;

namespace StudyPet.DTOs;

public class DashboardDto
{
    public string Nickname { get; set; } = "";
    public string ProfilePicture { get; set; } = "";

    public int Wallet { get; set; }
    public int Streak { get; set; }

    public PetDto? CurrentPet { get; set; }

    public List<PetDto> TopPets { get; set; } = [];

    public List<ModuleDto> Modules { get; set; } = [];

    public int CompletedModules { get; set; } 
    public int TotalModules { get; set; } 

    public List<AchievementsDto> UnlockedAchievements { get; set; } = [];
    public List<UserQuestDto> UserQuests { get; set; } = [];
}