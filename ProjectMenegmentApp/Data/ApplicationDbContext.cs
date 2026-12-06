using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProjectMenegmentApp.Models; 

namespace ProjectMenegmentApp.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<ProjectItem> Projects { get; set; }
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
