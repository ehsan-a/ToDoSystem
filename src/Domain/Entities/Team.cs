namespace Domain.Entities
{
    public class Team
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<User>? Users { get; set; }
        public List<MainTask>? MainTasks { get; set; }
    }
}
