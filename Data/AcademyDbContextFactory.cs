using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Academy.Configurator;

namespace Academy.Data;

public class AcademyDbContextFactory : IDesignTimeDbContextFactory<AcademyDbContext>
{
    public AcademyDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AcademyDbContext>();
        DbContextConfigurator.Configure(optionsBuilder);
        return new AcademyDbContext(optionsBuilder.Options);
    }
}