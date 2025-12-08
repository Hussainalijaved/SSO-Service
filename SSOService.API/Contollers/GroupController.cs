using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.Group;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;

namespace SSOService.API.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupController(IGroupService groupService)
        {
            _groupService = groupService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var groups = await _groupService.GetAllAsync();
            return Ok(groups);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var group = await _groupService.GetByIdAsync(id);
            if (group == null)
                return NotFound();

            return Ok(group);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GroupCreateDto group)
        {
            if (group == null)
                return BadRequest();

            var createdGroup = await _groupService.CreateAsync(group);
            return CreatedAtAction(nameof(GetById), new { id = createdGroup.Id }, createdGroup);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] GroupUpdateDto group)
        {
            if (group == null || group.Id != id)
                return BadRequest();

            try
            {
                var updatedGroup = await _groupService.UpdateAsync(group);
                return Ok(updatedGroup);
            }
            catch (System.Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            {
                try
                {
                    await _groupService.DeleteAsync(id);
                    return NoContent();
                }
                catch (System.Exception ex)
                {
                    return NotFound(new { message = ex.Message });
                }
            }
        }
    }
}
