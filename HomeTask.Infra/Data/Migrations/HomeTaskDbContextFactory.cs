using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HomeTask.HomeTask.Infra.Data
{
    public class HomeTaskDbContextFactory
        : IDesignTimeDbContextFactory<HomeTaskDbContext>
    {
        public HomeTaskDbContext CreateDbContext(string[] args)
        {
            var databasePath = Path.GetFullPath(
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "..",
                    "HomeTask.db"
                )
            );

            var optionsBuilder = new DbContextOptionsBuilder<HomeTaskDbContext>();

            optionsBuilder.UseSqlite($"Data Source={databasePath}");

            return new HomeTaskDbContext(optionsBuilder.Options);
        }
    }
}