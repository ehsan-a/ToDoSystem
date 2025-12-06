using Application.Interfaces;
using Application.Specifications.SubTasks;
using Domain.Entities;

namespace Application.Services
{
    public class SubTaskService : ISubTaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        public SubTaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task CreateAsync(SubTask subTask, CancellationToken cancellationToken)
        {
            await _unitOfWork.SubTasks.AddAsync(subTask, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new SubTaskSpec();
            var item = await _unitOfWork.SubTasks.GetByIdAsync(id, spec, cancellationToken);
            if (item == null) return;
            _unitOfWork.SubTasks.Delete(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<SubTask>> GetAllAsync(CancellationToken cancellationToken)
        {
            var spec = new SubTaskSpec();
            return await _unitOfWork.SubTasks.GetAllAsync(spec, cancellationToken);
        }

        public async Task<SubTask?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new SubTaskSpec();
            return await _unitOfWork.SubTasks.GetByIdAsync(id, spec, cancellationToken);
        }

        public async Task UpdateAsync(SubTask subTask, CancellationToken cancellationToken)
        {
            _unitOfWork.SubTasks.Update(subTask);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new SubTaskSpec();
            return await _unitOfWork.SubTasks.ExistsAsync(id, spec, cancellationToken);
        }
    }
}
