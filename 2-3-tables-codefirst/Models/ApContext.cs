using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace _2_3_tables_codefirst.Models
{
    public class ApContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public ApContext(DbContextOptions<ApContext> options) : base(options) // constructor called during execution
        {

        }
      

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
   
        }
    }
}
