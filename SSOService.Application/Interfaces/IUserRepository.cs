using SSOService.Domain.Entities;

namespace SSOService.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(int id);
        Task<User> GetByUsernameAsync(string username);
        Task<User> AddAsync(User user);
        Task<User> UpdateAsync(User user);
        Task DeleteAsync(User user);
        Task<User> GetByRefreshTokenAsync(string refreshToken);
        Task SaveChangesAsync();
        Task<IEnumerable<User>> GetAllAsync();
    }
}
