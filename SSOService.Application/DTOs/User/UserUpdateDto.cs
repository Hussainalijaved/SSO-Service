using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSOService.Application.DTOs.User
{
    public class UserUpdateDto
    {
        public string UserName { get; set; } = null!;
        public string? Email { get; set; }
        public int GroupId { get; set; }
        public int DivisionId { get; set; }
    }
}
