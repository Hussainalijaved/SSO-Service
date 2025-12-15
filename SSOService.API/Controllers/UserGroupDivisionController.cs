using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SSOService.Application.DTOs.UserGroupDivision;
using SSOService.Application.Interfaces;

namespace SSOService.API.Contollers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserGroupDivisionController : ControllerBase
    {
        private readonly IUserGroupDivisionService _service;

        public UserGroupDivisionController(IUserGroupDivisionService service)
        {
            _service = service;
        }
        [HttpGet("{groupId}/{divisionId}")]
        public async Task<IActionResult> GetUsers(int groupId, int divisionId)
        {
            var users = await _service.GetUsersByGroupAndDivisionAsync(groupId, divisionId);

            if (users == null || users.Count == 0)
                return NotFound("No users found for given Group & Division.");

            return Ok(users);
        }

        [HttpGet("by-user/{userId}")]
        public async Task<IActionResult> GetGroupsAndDivisionsByUserId(int userId)
        {
            var result = await _service.GetGroupsAndDivisionsByUserIdAsync(userId);
            return Ok(result);
        }
    }
}
