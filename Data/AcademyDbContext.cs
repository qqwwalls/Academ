using Microsoft.EntityFrameworkCore;
using Academy.Entities;
using Academy.Configurator;

namespace Academy.Data;

public class AcademyDbContext : DbContext
{
    public DbSet<Subject> Subjects { get; set; } = null!;
    public DbSet<Grade> Grades { get; set; } = null!;

    public AcademyDbContext() { }

    public AcademyDbContext(DbContextOptions<AcademyDbContext> options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            DbContextConfigurator.Configure(optionsBuilder);
        }
    }
}