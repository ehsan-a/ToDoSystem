using Domain.Entities;

namespace MvcToDoList.ViewModels
{
    public class TeamsViewModel
    {
        public List<Team> Teams { get; set; }

        public List<User> Users { get; set; }

        public List<MainTask> MainTasks { get; set; }

        public int SelectedTeamId { get; set; }
    }
}
