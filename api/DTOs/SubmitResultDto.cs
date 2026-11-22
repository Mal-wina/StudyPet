namespace StudyPet.DTOs;


public class SubmitResultDto
{
    public List<AnswerResultDto> Results { get; set; } = [];
    public bool ModuleCompleted { get; set; }
    public int TotalCoinsEarned { get; set; }
    public int Wallet { get; set; }
}