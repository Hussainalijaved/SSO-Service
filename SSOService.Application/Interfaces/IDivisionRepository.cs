using SSOService.Domain.Entities;

namespace SSOService.Application.Interfaces
{
    public interface IDivisionRepository
    {
        Task CreateAsync(Division division);
        Task<IEnumerable<Division>> GetAllAsync();
        Task<Division?> GetByIdAsync(int id);
        Task UpdateAsync(Division division);
        Task DeleteAsync(Division division);
        Task SaveChangesAsync();
    }
}
