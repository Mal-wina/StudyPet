
namespace BasicStudyPet.Models;

public class FeedingLog
{

    public int Id { get; set; }

    public int PetId { get; set; }

    public Pet Pet { get; set; } = null!;

    public int CoinsSpent { get; set; }

    public int WeightGained { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}