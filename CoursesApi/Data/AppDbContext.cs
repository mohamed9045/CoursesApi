using CoursesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().HasData(
                new Course { ID = 1, Crs_name = "C#", Crs_desc = "C# Fundamentals", Duration = 40 },
                new Course { ID = 2, Crs_name = "SQL", Crs_desc = "SQL Server Basics", Duration = 30 },
                new Course { ID = 3, Crs_name = "WebAPI", Crs_desc = "ASP.NET Core Web API", Duration = 25 }
            );
        }
    }
}
