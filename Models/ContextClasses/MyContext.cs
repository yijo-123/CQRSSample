using CoreCQRS_0.Models.Entitites;
using Microsoft.EntityFrameworkCore;

namespace CoreCQRS_0.Models.ContextClasses
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Author> Authors { get; set; }
    }
}
