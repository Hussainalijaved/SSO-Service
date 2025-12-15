using System.Net.Http.Headers;
using System.Net.Http.Json;
using MasterAPI.DTOs;
using SSOService.Application.DTOs.Division;
using SSOService.Application.DTOs.Group;
using SSOService.Application.DTOs.User;
using SSOService.Application.DTOs.UserGroupDivision;

namespace MasterAPI.Services
{
   
    public class UserAggregationService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public UserAggregationService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<List<UserProfileDto>> GetAllUserProfiles()
        {
            var client = _httpClientFactory.CreateClient("SSOApi");
            

            var users = await client.GetFromJsonAsync<List<UserReadDto>>("api/User") 
                ?? new List<UserReadDto>();

            if (users.Count == 0)
                return new List<UserProfileDto>();

            var allGroups = await client.GetFromJsonAsync<List<GroupReadDto>>("api/Group") 
                ?? new List<GroupReadDto>();

            var allDivisions = await client.GetFromJsonAsync<List<DivisionReadDto>>("api/Division") 
                ?? new List<DivisionReadDto>();

            var userProfiles = new List<UserProfileDto>();

            foreach (var user in users)
            {
                var userGroupDivisions = await client.GetFromJsonAsync<List<UserGroupDivisionDto>>(
                    $"api/UserGroupDivision/by-user/{user.Id}"
                ) ?? new List<UserGroupDivisionDto>();

                var userGroups = userGroupDivisions
                    .Select(ugd => allGroups.FirstOrDefault(g => g.Id == ugd.GroupId))
                    .Where(g => g != null)
                    .Cast<GroupReadDto>()
                    .Distinct()
                    .ToList();

                var userDivisions = userGroupDivisions
                    .Select(ugd => allDivisions.FirstOrDefault(d => d.Id == ugd.DivisionId))
                    .Where(d => d != null)
                    .Cast<DivisionReadDto>()
                    .Distinct()
                    .ToList();

                userProfiles.Add(new UserProfileDto
                {
                    User = user,
                    Groups = userGroups,
                    Divisions = userDivisions
                });
            }

            return userProfiles;
        }
    }
}
