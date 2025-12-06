using Microsoft.EntityFrameworkCore;
using Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class MvcToDoListContext : IdentityDbContext<User>
    {
        public MvcToDoListContext(DbContextOptions<MvcToDoListContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            foreach (var foreignKey in builder.Model.GetEntityTypes()
             .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
        public DbSet<MainTask> MainTask { get; set; } = default!;
        public DbSet<SoloTask> SoloTask { get; set; } = default!;
        public DbSet<SubTask> SubTask { get; set; } = default!;
        public DbSet<Team> Team { get; set; } = default!;
        public DbSet<User> User { get; set; } = default!;

    }
}
