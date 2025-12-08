using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SSOService.Application.DTOs.Division;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;


namespace SSOService.Application.Services
{
    public class DivisionService : IDivisionService
    {
        private readonly IDivisionRepository _divisionRepository;

        public DivisionService(IDivisionRepository divisionRepository)
        {
            _divisionRepository = divisionRepository;
        }

        
        public async Task<DivisionReadDto> CreateDivisionAsync(DivisionCreateDto dto)
        {
            var division = new Division
            {
                Name = dto.Name
            };

            await _divisionRepository.CreateAsync(division);
            await _divisionRepository.SaveChangesAsync();

            return new DivisionReadDto
            {
                Id = division.Id,
                Name = division.Name
            };
        }

        // Get All Divisions
        public async Task<List<DivisionReadDto>> GetAllDivisionsAsync()
        {
            var divisions = await _divisionRepository.GetAllAsync();
            return divisions.Select(d => new DivisionReadDto { Id = d.Id, Name = d.Name }).ToList();
        }

        // Get Division by Id
        public async Task<DivisionReadDto?> GetDivisionByIdAsync(int id)
        {
            var division = await _divisionRepository.GetByIdAsync(id);
            return division == null ? null : new DivisionReadDto { Id = division.Id, Name = division.Name };
        }

        // Update Division
        public async Task<DivisionReadDto> UpdateDivisionAsync(int id, DivisionUpdateDto dto)
        {
            var division = await _divisionRepository.GetByIdAsync(id);
            if (division == null) throw new Exception("Division not found");

            division.Name = dto.Name;

            await _divisionRepository.UpdateAsync(division);
            await _divisionRepository.SaveChangesAsync();

            return new DivisionReadDto { Id = division.Id, Name = division.Name };
        }

        // Delete Division
        public async Task DeleteDivisionAsync(int id)
        {
            var division = await _divisionRepository.GetByIdAsync(id);
            if (division == null) throw new Exception("Division not found");

            await _divisionRepository.DeleteAsync(division);
            await _divisionRepository.SaveChangesAsync();
        }
    }
}
