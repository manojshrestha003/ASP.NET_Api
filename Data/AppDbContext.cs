using Microsoft.EntityFrameworkCore;
using ASP.NET_web_API.Models;

namespace ASP.NET_web_API.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

    }
}
