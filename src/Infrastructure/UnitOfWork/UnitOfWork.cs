using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Infrastructure.Repositories;

namespace Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly MvcToDoListContext _context;

        public IGenericRepository<MainTask> MainTasks { get; }
        public IGenericRepository<SubTask> SubTasks { get; }
        public IGenericRepository<SoloTask> SoloTasks { get; }
        public IGenericRepository<Team> Teams { get; }
        public IGenericRepository<User> Users { get; }

        public UnitOfWork(MvcToDoListContext context)
        {
            _context = context;

            MainTasks = new GenericRepository<MainTask>(_context);
            SubTasks = new GenericRepository<SubTask>(_context);
            SoloTasks = new GenericRepository<SoloTask>(_context);
            Teams = new GenericRepository<Team>(_context);
            Users = new GenericRepository<User>(_context);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => _context.SaveChangesAsync(cancellationToken);
    }
}
