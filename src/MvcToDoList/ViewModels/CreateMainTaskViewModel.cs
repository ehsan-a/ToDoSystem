using Domain.Entities;

namespace MvcToDoList.ViewModels
{
    public class CreateMainTaskViewModel
    {
     
        public string Title { get; set; }
        public string Description { get; set; }
        public string SelectedTeam { get; set; }

        public List<Team> Teams { get; set; }
        public List<User> Users { get; set; }

      
        public List<SubTaskForm> SubTasks { get; set; } = new();
    }

    public class SubTaskForm
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string AssignedUserId { get; set; }
        public string Deadline { get; set; }
        public string Status { get; set; }
    }
}

