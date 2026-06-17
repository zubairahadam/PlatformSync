using Microsoft.EntityFrameworkCore;
using PlatformSync.Entities;

namespace PlatformSync.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Platform> Platforms { get; set; }
    public DbSet<Well> Wells { get; set; }

}
