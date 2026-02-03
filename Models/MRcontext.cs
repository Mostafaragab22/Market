using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
namespace Market.Models
{
    public class MRcontext: IdentityDbContext<Account>
    {
        public DbSet<Products> Products { get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }

        public MRcontext(DbContextOptions<MRcontext> options) : base(options) { }
    }
}
