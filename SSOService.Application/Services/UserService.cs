using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using SSOService.Application.DTOs.User;
using SSOService.Application.Interfaces;
using SSOService.Domain.Entities;


namespace SSOService.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserGroupDivisionRepository _ugdRepository;
        public UserService(IUserRepository userRepository, 
            IUserGroupDivisionRepository ugdRepository)
        {
            _userRepository = userRepository;
            _ugdRepository = ugdRepository;
        }

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            var relations = await _ugdRepository.GetAllAsync();

            return users.Select(u =>
            {
                var map = relations.FirstOrDefault(r => r.UserId == u.Id);

                return new UserReadDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    GroupId = map?.GroupId ?? 0,
                    DivisionId = map?.DivisionId ?? 0
                };
            });
        }

        public async Task<UserReadDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return null;

            var relation = (await _ugdRepository.GetAllAsync())
                           .FirstOrDefault(x => x.UserId == id);

            return new UserReadDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                GroupId = relation?.GroupId ?? 0,
                DivisionId = relation?.DivisionId ?? 0
            };
        }

        public async Task<UserReadDto> AddAsync(UserCreateDto dto)
        {
            var user = new User
            {
                Name = dto.Username,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                RefreshToken = null,
                RefreshTokenExpiry = DateTime.MinValue
            };

            var created = await _userRepository.AddAsync(user);

            
            var map = new UserGroupDivision
            {
                UserId = created.Id,
                GroupId = dto.GroupId,
                DivisionId = dto.DivisionId
            };

            await _ugdRepository.AddAsync(map);
            await _ugdRepository.SaveChangesAsync();

            return new UserReadDto
            {
                Id = created.Id,
                Name = created.Name,
                Email = created.Email,
                GroupId = dto.GroupId,
                DivisionId = dto.DivisionId
            };
        }

        public async Task<bool> UpdateUserAsync(int id, UserUpdateDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            user.Name = dto.UserName ?? user.Name;
            user.Email = dto.Email ?? user.Email;

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();
          
            var relations = await _ugdRepository.GetAllAsync();
            var map = relations.FirstOrDefault(x => x.UserId == id);

            if (map != null)
            {
                map.GroupId = dto.GroupId;
                map.DivisionId = dto.DivisionId;
                await _ugdRepository.UpdateAsync(map);
                await _ugdRepository.SaveChangesAsync();
            }
            else
            {
                await _ugdRepository.AddAsync(new UserGroupDivision
                {
                    UserId = id,
                    GroupId = dto.GroupId,
                    DivisionId = dto.DivisionId
                });
                await _ugdRepository.SaveChangesAsync();
            }

            return true;
        }
        // Delete
        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null) return false;

            await _userRepository.DeleteAsync(user);
            await _userRepository.SaveChangesAsync();
            return true;
        }


        // Hash password
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
