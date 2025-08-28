using BlogApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogApi.DAL
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) 
        {
            
        }

        public DbSet<Post> Posts {  get; set; } 

        public DbSet<Comment> Comments { get; set; }
    }
}
