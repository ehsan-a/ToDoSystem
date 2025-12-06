namespace MvcToDoList.ViewModels
{
    public class SoloTasksViewModel
    {
        public List<SoloTaskDto> SoloTasks { get; set; }
        public UserDto CurrentUser { get; set; }
    }

    public class SoloTaskDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Deadline { get; set; }
        public string Status { get; set; }
        public string UserId { get; set; }
    }

    public class UserDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
    }
}
