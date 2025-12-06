using Application.Interfaces;
using Application.Specifications.Users;
using Domain.Entities;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<User?> GetByIdAsync(string id, CancellationToken cancellationToken)
        {
            var spec = new UserSpec();
            return await _unitOfWork.Users.GetByIdAsync(id, spec, cancellationToken);
        }
    }
}
