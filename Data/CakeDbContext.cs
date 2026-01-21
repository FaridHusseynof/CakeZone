using CakeZone.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CakeZone.Data
{
    public class CakeDbContext : IdentityDbContext<AppUser>
    {
        public CakeDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Cake> cakes { get; set; }
    }
}
