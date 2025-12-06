using Domain.Entities;

public class UserManagementViewModel
{
    public List<User> Users { get; set; }
    public List<Team> Teams { get; set; }
    public string SearchQuery { get; set; }
    public string RoleFilter { get; set; }
    public string StatusFilter { get; set; }

    public IEnumerable<User> FilteredUsers =>
        Users
            .Where(u => string.IsNullOrEmpty(SearchQuery) ||
                u.FirstName.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                u.LastName.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
}
