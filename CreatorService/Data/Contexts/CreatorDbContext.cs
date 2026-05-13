using CreatorService.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CreatorService.Data.Contexts;

public class CreatorDbContext(DbContextOptions<CreatorDbContext> options)
    : DbContext(options)
{
    public DbSet<CreatorEntity> Creators { get; set; } = null!;
}