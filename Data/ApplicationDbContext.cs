using Microsoft.EntityFrameworkCore;
using ToDoList.Api.Entitites;

namespace ToDoList.Api.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();

    public DbSet<Status> Status => Set<Status>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .Entity<Status>()
            .HasData(
                new Status { Id = 1, Title = "Not Completed" },
                new Status { Id = 2, Title = "In Progress" },
                new Status { Id = 3, Title = "Completed" }
            );
    }
}
