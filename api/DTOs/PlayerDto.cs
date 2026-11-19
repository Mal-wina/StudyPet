namespace BasicStudyPet.DTOs;

public class PlayerDto
{
    public string Id { get; set; } = "";
    public string Nickname { get; set; } = "";
    public string ProfilePicture { get; set; } = "";
    public int Wallet { get; set; }
    public int Streak { get; set; }
    public int LongestStreak { get; set; }

    public PetDto? Pet { get; set; }

    public int CompletedModules { get; set; }
    public int TotalModules { get; set; }
}