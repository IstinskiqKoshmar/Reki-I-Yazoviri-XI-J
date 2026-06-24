using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;
using RekiYazoviri.Services;

namespace RekiYazoviri.Tests;

public class RiverCrudTests
{
    private WaterObjectsDbContext context = null!;
    private RiverService riverService = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<WaterObjectsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new WaterObjectsDbContext(options);
        context.Database.EnsureCreated();
        riverService = new RiverService(context);
    }

    [TearDown]
    public void TearDown()
    {
        context.Dispose();
    }

    [Test]
    public async Task CreateAsyncAddsRiver()
    {
        var river = CreateTestRiver();

        await riverService.CreateAsync(river);
        var savedRiver = await riverService.GetByIdAsync(river.Id);

        Assert.That(savedRiver, Is.Not.Null);
        Assert.That(savedRiver!.Name, Is.EqualTo("Тунджа"));
    }

    [Test]
    public async Task GetAllAsyncReturnsSeededAndCreatedRivers()
    {
        await riverService.CreateAsync(CreateTestRiver());

        var rivers = await riverService.GetAllAsync();

        Assert.That(rivers.Count, Is.GreaterThanOrEqualTo(6));
    }

    [Test]
    public async Task UpdateAsyncChangesRiverWaterLevel()
    {
        var river = await riverService.CreateAsync(CreateTestRiver());
        river.WaterLevelStatus = "Високо";

        var updated = await riverService.UpdateAsync(river);
        var savedRiver = await riverService.GetByIdAsync(river.Id);

        Assert.That(updated, Is.True);
        Assert.That(savedRiver!.WaterLevelStatus, Is.EqualTo("Високо"));
    }

    [Test]
    public async Task DeleteAsyncRemovesRiver()
    {
        var river = await riverService.CreateAsync(CreateTestRiver());

        var deleted = await riverService.DeleteAsync(river.Id);
        var savedRiver = await riverService.GetByIdAsync(river.Id);

        Assert.That(deleted, Is.True);
        Assert.That(savedRiver, Is.Null);
    }

    private static River CreateTestRiver()
    {
        return new River
        {
            Name = "Тунджа",
            Source = "Стара планина",
            FlowsThroughCities = "Калофер, Ямбол, Елхово",
            FlowsInto = "Марица",
            LengthKm = 390,
            Region = "Централна и Югоизточна България",
            WaterLevelStatus = "Нормално",
            Description = "Тунджа е важна река за Южна България и районите около Ямбол и Елхово."
        };
    }
}
