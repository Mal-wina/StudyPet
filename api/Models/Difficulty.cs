using StudyPet.Enums;

namespace StudyPet.Models
{
    public class Difficulty
    {

        public int Id { get; set; }

        public DifficultyLevel DifficultyLevel { get; set; }

        public int CoinsGranted { get; set; }

        public List<ModuleTask> AllTasks { get; set; } = [];

    }
}