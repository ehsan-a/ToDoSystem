using Application.Interfaces;
using Application.Specifications.MainTasks;
using Domain.Entities;

namespace Application.Services
{
    public class MainTaskService : IMainTaskService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MainTaskService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task CreateAsync(MainTask mainTask, CancellationToken cancellationToken)
        {
            await _unitOfWork.MainTasks.AddAsync(mainTask, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new MainTasksSpec();
            var item = await _unitOfWork.MainTasks.GetByIdAsync(id, spec, cancellationToken);
            if (item == null) return;
            _unitOfWork.MainTasks.Delete(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<MainTask>> GetAllAsync(CancellationToken cancellationToken)
        {
            var spec = new MainTasksSpec();
            return await _unitOfWork.MainTasks.GetAllAsync(spec, cancellationToken);
        }

        public async Task<MainTask?> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new MainTasksSpec();
            return await _unitOfWork.MainTasks.GetByIdAsync(id, spec, cancellationToken);
        }

        public async Task UpdateAsync(MainTask mainTask, CancellationToken cancellationToken)
        {
            _unitOfWork.MainTasks.Update(mainTask);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken)
        {
            var spec = new MainTasksSpec();
            return await _unitOfWork.MainTasks.ExistsAsync(id, spec, cancellationToken);
        }
    }
}
