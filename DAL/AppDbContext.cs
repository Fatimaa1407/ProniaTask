using Microsoft.EntityFrameworkCore;
using ProniaTask.Models;

namespace ProniaTask.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

       public  DbSet<Product> Products { get; set; }
        public  DbSet<Category> Categories { get; set; }
       public  DbSet<Review> Reviews { get; set; }
        public  DbSet<Tag> Tags { get; set; }

    }
}
