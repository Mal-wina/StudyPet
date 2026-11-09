
namespace BasicStudyPet.Models
{
    public class ModuleTask
    {
        public int Id { get; set; }

        public int ModuleId { get; set; }

        public Module Module { get; set; } = null!;

        public int DifficultyId { get; set; }

        public Difficulty Difficulty { get; set; } = null!;

        public string Question { get; set; } = "";

        public int SortOrder { get; set; } = 0;

        public string? Explanation { get; set; }

        public DateTime? DeletedAt { get; set; }

        public List<TaskOption> Options { get; set; } = [];

    }
}