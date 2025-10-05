using DSR.BK.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DSR.BK.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }       
        public virtual DbSet<User> Users { get; set; }
    }
}
