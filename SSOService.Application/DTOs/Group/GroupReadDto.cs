using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SSOService.Application.DTOs.Group
{
    public class GroupReadDto
    {
         public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; }
    }

}
