namespace BasicStudyPet.Models
{
    public class Module
    {

        public int Id { get; set; }

        public string Name { get; set; } = "";

        public string? Description { get; set; }

        public DateTime? DeletedAt { get; set; }

        public List<ModuleTask> AllTasks { get; set; } = [];

    }
}