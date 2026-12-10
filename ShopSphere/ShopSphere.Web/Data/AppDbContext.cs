using Microsoft.EntityFrameworkCore;
using ShopSphere.Web.Models;

namespace ShopSphere.Web.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<clsUser> tblUsers { get; set; }

    }
}
