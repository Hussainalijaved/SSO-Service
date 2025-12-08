using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SSOService.Application.DTOs.Division;

namespace SSOService.Application.Interfaces
{
    public interface IDivisionService
    {
        Task<DivisionReadDto> CreateDivisionAsync(DivisionCreateDto dto);
        Task<List<DivisionReadDto>> GetAllDivisionsAsync();
        Task<DivisionReadDto?> GetDivisionByIdAsync(int id);
        Task<DivisionReadDto> UpdateDivisionAsync(int id, DivisionUpdateDto dto);
        Task DeleteDivisionAsync(int id);
    }
}
