using Domain.Entities;

namespace MvcToDoList.ViewModels
{
    public class ProfileViewModel
    {
        public User CurrentUser { get; set; }
        public Team UserTeam { get; set; }
        public List<SoloTask>? SoloTasks { get; set; }
        public List<SubTask>? SubTasks { get; set; }
        public IEnumerable<User>? Users { get; set; }
    }
}
