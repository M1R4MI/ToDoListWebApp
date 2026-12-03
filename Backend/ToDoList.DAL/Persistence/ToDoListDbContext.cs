using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ToDoList.DAL.Entities;

namespace ToDoList.DAL.Persistence
{
    public class ToDoListDbContext : DbContext
    {
        public ToDoListDbContext()
        {            
        }

        public ToDoListDbContext(DbContextOptions<ToDoListDbContext> options)
            :base(options)
        {            
        }

        public DbSet<ItemRecord> Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.UseCollation("SQL_Ukrainian_CP1251_CS_AS");
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(ToDoListDbContext).Assembly);
        }
    }
}