using MasterAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MasterAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserProfileController : ControllerBase
    {
        private readonly UserAggregationService _userAggregationService;

        public UserProfileController(UserAggregationService userAggregationService)
        {
              _userAggregationService = userAggregationService;
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllUserProfiles()
        {
            var result = await _userAggregationService.GetAllUserProfiles();

            return Ok(result);
        }
    }
}
