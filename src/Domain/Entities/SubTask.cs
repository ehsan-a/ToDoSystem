namespace Domain.Entities
{
    public enum SubTaskStatus
    {
        Success, Failure, Pending
    }
    public class SubTask
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string UserId { get; set; }
        public User? User { get; set; }
        public DateTime Deadline { get; set; }
        public SubTaskStatus Status { get; set; }
        public int MainTaskId { get; set; }
        public MainTask? MainTask { get; set; }

    }
}
