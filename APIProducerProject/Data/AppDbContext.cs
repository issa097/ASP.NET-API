using APIProducerProject.Model;
using Microsoft.EntityFrameworkCore;

namespace APIProducerProject.Data
{
    public class AppDbContext : DbContext
      
    {

        public AppDbContext(DbContextOptions<AppDbContext> option):base(option) { 
        
        
        }

        public DbSet<Citizens>Citizen {  get; set; }
        public DbSet<Products> Products { get; set; }
    }
}
