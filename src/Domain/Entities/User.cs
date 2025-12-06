using Microsoft.AspNetCore.Identity;

namespace Domain.Entities
{
    public class User : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public List<SubTask>? SubTasks { get; set; }
        public int? TeamId { get; set; }
        public Team? Team { get; set; }
        public List<SoloTask>? SoloTasks { get; set; }
    }
}
