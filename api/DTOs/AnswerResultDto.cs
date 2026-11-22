namespace StudyPet.DTOs;


public class AnswerResultDto
{
    public int TaskId { get; set; }
    public bool IsCorrect { get; set; }
    public int CoinsEarned { get; set; }
    public bool AlreadySolved { get; set; }
}