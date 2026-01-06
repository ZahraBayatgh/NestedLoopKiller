using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace NestedLoopKiller.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
    }

}
