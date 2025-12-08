using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using EGREETINGSCARDS.Models;
using Humanizer;

namespace EGREETINGSCARDS.Database
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
           
            
        }
        public DbSet <User> Users { get; set; }
        public DbSet <Admin> Admins { get; set; }
        
         

    }
}
