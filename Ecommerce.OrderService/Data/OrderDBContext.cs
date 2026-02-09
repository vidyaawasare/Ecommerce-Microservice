using Microsoft.EntityFrameworkCore;
using Ecommerce.Model;
namespace Ecommerce.OrderService.Data
{
    public class OrderDBContext:DbContext
    {
        public OrderDBContext(DbContextOptions<OrderDBContext> options) : base(options)
        {
            Database.EnsureCreated();
        }
        public DbSet<OrderModel> Orders { get; set; }
    }
}
