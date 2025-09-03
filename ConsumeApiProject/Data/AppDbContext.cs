using APIProducerProject.Model;
using ConsumeApiProject.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ConsumeApiProject.Data
{
    public class AppDbContext : DbContext
      
    {

        public AppDbContext(DbContextOptions<AppDbContext> option):base(option) { 
        
        
        }

        public DbSet<Employees> Employees {  get; set; }
        public DbSet<Products> Products { get; set; }
        public DbSet<ShowProduct> ShowProduct { get; set; }

    }
}
