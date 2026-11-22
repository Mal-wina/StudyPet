namespace StudyPet.DTOs;

public class LeaderboardPageDto
{
    public List<LeaderboardEntryDto> Entries { get; set; } = [];
    public int CurrentPage { get; set; }

    public bool HasNextPage { get; set; }
    public int TotalPages { get; set; }
}