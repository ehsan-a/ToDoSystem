using Domain.Entities;

namespace MvcToDoList.ViewModels
{
    public class MainTasksViewModel
    {
        public string SearchQuery { get; set; }
        public int SelectedTeam { get; set; }
        public string SortBy { get; set; }

        public List<Team> Teams { get; set; }
        public List<MainTask> MainTasks { get; set; }
        public List<SubTask> SubTasks { get; set; }
    }
}
