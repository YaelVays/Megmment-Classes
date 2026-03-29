using Microsoft.EntityFrameworkCore;
using MegmmentClasses.Core.Entities;

namespace MegmmentClasses.Data
{
    public class DataContext : DbContext
    {
        public DbSet<Course> course { get; set; }
        public DbSet<Student> student { get; set; }
        public DbSet<Teacher> teacher { get; set; }
        public DbSet<AppUser> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=MegmmentClassesDB");
            optionsBuilder.LogTo(wl => Console.WriteLine(wl));
        }
    }
}
