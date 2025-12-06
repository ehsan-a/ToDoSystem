using Domain.Entities;

namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<MainTask> MainTasks { get; }
        IGenericRepository<SubTask> SubTasks { get; }
        IGenericRepository<SoloTask> SoloTasks { get; }
        IGenericRepository<Team> Teams { get; }
        IGenericRepository<User> Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
