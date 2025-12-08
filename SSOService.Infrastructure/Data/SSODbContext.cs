using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SSOService.Domain.Entities;

namespace SSOService.Infrastructure.Data
{
    public class SSODbContext: DbContext
    {
        public SSODbContext(DbContextOptions<SSODbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Division> Divisions => Set<Division>();
        public DbSet<Group> Groups => Set<Group>();
        public DbSet<UserGroupDivision> UserGroupDivisions => Set<UserGroupDivision>();
    }
}
