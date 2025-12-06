using Application.Interfaces;
using Application.Specifications.SoloTasks;
using Domain.Entities;

namespace Application.Services
{
    public class SoloTaskService : ISoloTaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        public SoloTaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task CreateAsync(SoloTask soloTask, CancellationToken cancellationToken)
        {
            await _unitOfWork.SoloTasks.AddAsync(soloTask, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new SoloTaskSpec();
            var item = await _unitOfWork.SoloTasks.GetByIdAsync(id, spec, cancellationToken);
            if (item == null) return;
            _unitOfWork.SoloTasks.Delete(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<SoloTask>> GetAllAsync(CancellationToken cancellationToken)
        {
            var spec = new SoloTaskSpec();
            return await _unitOfWork.SoloTasks.GetAllAsync(spec, cancellationToken);
        }

        public async Task<SoloTask?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new SoloTaskSpec();
            return await _unitOfWork.SoloTasks.GetByIdAsync(id, spec, cancellationToken);
        }

        public async Task UpdateAsync(SoloTask soloTask, CancellationToken cancellationToken)
        {
            _unitOfWork.SoloTasks.Update(soloTask);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new SoloTaskSpec();
            return await _unitOfWork.SoloTasks.ExistsAsync(id, spec, cancellationToken);
        }
    }
}
