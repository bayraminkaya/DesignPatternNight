using DesignPatternNight.Entities;
using Microsoft.EntityFrameworkCore;

namespace DesignPatternNight.Context
{
    public class BankContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-5V6MJ7S;initial catalog=DesignPatternChainNight;integrated security=true;trust server certificate=true");
        }
        public DbSet<CustomerProcess> CustomerProcesses { get; set; }
    }
}
