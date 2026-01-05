using Microsoft.EntityFrameworkCore;
using MVC_Introduction.Models.Entities;

namespace MVC_Introduction.Data
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions options) : base(options)
        {
        }
        protected MyContext()
        {
            
        }

        public DbSet<Category> categories { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());

        }
    }
}
