using Application.Interfaces;
using Application.Specifications.Teams;
using Domain.Entities;

namespace Application.Services
{
    public class TeamService : ITeamService
    {
        private readonly IUnitOfWork _unitOfWork;
        public TeamService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task CreateAsync(Team team, CancellationToken cancellationToken)
        {
            await _unitOfWork.Teams.AddAsync(team, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new TeamSpec();
            var item = await _unitOfWork.Teams.GetByIdAsync(id, spec, cancellationToken);
            if (item == null) return;
            _unitOfWork.Teams.Delete(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<Team>> GetAllAsync(CancellationToken cancellationToken)
        {
            var spec = new TeamSpec();
            return await _unitOfWork.Teams.GetAllAsync(spec, cancellationToken);
        }

        public async Task<Team?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new TeamSpec();
            return await _unitOfWork.Teams.GetByIdAsync(id, spec, cancellationToken);
        }

        public async Task UpdateAsync(Team team, CancellationToken cancellationToken)
        {
            _unitOfWork.Teams.Update(team);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new TeamSpec();
            return await _unitOfWork.Teams.ExistsAsync(id, spec, cancellationToken);
        }
    }
}
