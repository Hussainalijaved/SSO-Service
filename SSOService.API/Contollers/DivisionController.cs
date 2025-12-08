using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.Division;
using SSOService.Application.Interfaces;

namespace SSOService.API.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DivisionController : ControllerBase
    {
        private readonly IDivisionService _divisionService;

        public DivisionController(IDivisionService divisionService)
        {
            _divisionService = divisionService;
        }

        [HttpGet]
        public async Task<IActionResult> GellAllDivision()
        {
            var divisions = await _divisionService.GetAllDivisionsAsync();
            return Ok(divisions);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAllDivisionById(int id)
        {
            var divisions = await _divisionService.GetDivisionByIdAsync(id);
            if (divisions == null)
            {
                return NotFound();
            }
            return Ok(divisions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateDivision(DivisionCreateDto newDivision)
        {
            var createdivision = await _divisionService.CreateDivisionAsync(newDivision);
            return CreatedAtAction(nameof(GetAllDivisionById), new { id = createdivision.Id }, createdivision);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDivision(int id, [FromBody] DivisionUpdateDto newDivision)
        {
            var updatedivision = await _divisionService.UpdateDivisionAsync(id, newDivision);
            return Ok(updatedivision);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDivision(int id)
        {
            await _divisionService.DeleteDivisionAsync(id);
            return NoContent();
        }
    }
}
