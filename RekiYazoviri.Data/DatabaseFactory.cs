using Microsoft.EntityFrameworkCore;

namespace RekiYazoviri.Data;

public static class DatabaseFactory
{
    public static WaterObjectsDbContext CreateSqliteContext(string databasePath)
    {
        var options = new DbContextOptionsBuilder<WaterObjectsDbContext>()
            .UseSqlite($"Data Source={databasePath}")
            .Options;

        var context = new WaterObjectsDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}
