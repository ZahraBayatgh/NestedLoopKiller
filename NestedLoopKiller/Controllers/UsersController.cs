using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NestedLoopKiller.Data;

namespace NestedLoopKiller.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UsersController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("manual-on2")]
        public IActionResult Manual_On2()
        {
            var users = _db.Users.AsNoTracking().ToList();
            var orders = _db.Orders.AsNoTracking().ToList();

            var result = new List<User>();

            foreach (var user in users)
            {
                foreach (var order in orders)
                {
                    if (order.UserId == user.Id)
                    {
                        result.Add(user);
                        break;
                    }
                }
            }

            return Ok(result.Count);
        }
        [HttpGet("manual-on")]
        public IActionResult Manual_On()
        {
            var users = _db.Users.AsNoTracking().ToList();
            var orders = _db.Orders.AsNoTracking().ToList();

            var orderUserIds = new HashSet<int>();
            foreach (var o in orders)
                orderUserIds.Add(o.UserId);

            var result = new List<User>();

            foreach (var user in users)
            {
                if (orderUserIds.Contains(user.Id))
                    result.Add(user);
            }

            return Ok(result.Count);
        }
        [HttpGet("linq-on2")]
        public IActionResult Linq_On2()
        {
            var users = _db.Users.AsNoTracking().ToList();
            var orders = _db.Orders.AsNoTracking().ToList();

            var result = users
                .Where(u => orders.Any(o => o.UserId == u.Id))
                .ToList();

            return Ok(result.Count);
        }
        [HttpGet("linq-on")]
        public IActionResult Linq_On()
        {
            var users = _db.Users.AsNoTracking().ToList();
            var orders = _db.Orders.AsNoTracking().ToList();

            var orderUserIds = orders
                .Select(o => o.UserId)
                .ToHashSet();

            var result = users
                .Where(u => orderUserIds.Contains(u.Id))
                .ToList();

            return Ok(result.Count);
        }

    }
}
