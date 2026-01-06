using BenchmarkDotNet.Attributes;
using Microsoft.EntityFrameworkCore;

namespace NestedLoopKiller.Data
{
    [MemoryDiagnoser]
    public class SqlServerBenchmarks
    {
        private List<User> users;
        private List<Order> orders;
        private HashSet<int> orderUserIds;

        [GlobalSetup]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlServer("Server=.;Database=BigOPerfDb;Trusted_Connection=True;TrustServerCertificate=True")
                .Options;

            using var db = new AppDbContext(options);

            users = db.Users.AsNoTracking().ToList();
            orders = db.Orders.AsNoTracking().ToList();
            orderUserIds = orders.Select(o => o.UserId).ToHashSet();
        }

        [Benchmark]
        public int Manual_On2()
        {
            int count = 0;
            foreach (var u in users)
                foreach (var o in orders)
                    if (o.UserId == u.Id) { count++; break; }
            return count;
        }

        [Benchmark]
        public int Manual_On()
        {
            int count = 0;
            foreach (var u in users)
                if (orderUserIds.Contains(u.Id)) count++;
            return count;
        }

        [Benchmark]
        public int Linq_On2()
            => users.Count(u => orders.Any(o => o.UserId == u.Id));

        [Benchmark]
        public int Linq_On()
            => users.Count(u => orderUserIds.Contains(u.Id));
    }

}
