using SSOService.Application.DTOs.Division;
using SSOService.Application.DTOs.Group;
using SSOService.Application.DTOs.User;

namespace MasterAPI.DTOs
{
    public class UserProfileDto
    {
        public UserReadDto User { get; set; }
        public List<GroupReadDto> Groups { get; set; }
        public List<DivisionReadDto> Divisions { get; set; }
    }
}
