namespace Domain.Entities
{
    public class MainTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<SubTask>? SubTasks { get; set; }
        public int TeamId { get; set; }
        public Team? Team { get; set; }
    }
}
