using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;
using RekiYazoviri.Services;

namespace RekiYazoviri.Tests;

public class ReservoirCrudTests
{
    private WaterObjectsDbContext context = null!;
    private ReservoirService reservoirService = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<WaterObjectsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new WaterObjectsDbContext(options);
        context.Database.EnsureCreated();
        reservoirService = new ReservoirService(context);
    }

    [TearDown]
    public void TearDown()
    {
        context.Dispose();
    }

    [Test]
    public async Task CreateAsyncAddsReservoir()
    {
        var reservoir = CreateTestReservoir();

        await reservoirService.CreateAsync(reservoir);
        var savedReservoir = await reservoirService.GetByIdAsync(reservoir.Id);

        Assert.That(savedReservoir, Is.Not.Null);
        Assert.That(savedReservoir!.Name, Is.EqualTo("Жребчево"));
    }

    [Test]
    public async Task GetFishingReservoirsAsyncReturnsOnlyAllowedPlaces()
    {
        var reservoirs = await reservoirService.GetFishingReservoirsAsync();

        Assert.That(reservoirs, Is.Not.Empty);
        Assert.That(reservoirs.All(reservoir => reservoir.IsFishingAllowed), Is.True);
    }

    [Test]
    public async Task UpdateAsyncChangesReservoirPurpose()
    {
        var reservoir = await reservoirService.CreateAsync(CreateTestReservoir());
        reservoir.Purpose = "Напояване, риболов и туризъм";

        var updated = await reservoirService.UpdateAsync(reservoir);
        var savedReservoir = await reservoirService.GetByIdAsync(reservoir.Id);

        Assert.That(updated, Is.True);
        Assert.That(savedReservoir!.Purpose, Is.EqualTo("Напояване, риболов и туризъм"));
    }

    [Test]
    public async Task DeleteAsyncRemovesReservoir()
    {
        var reservoir = await reservoirService.CreateAsync(CreateTestReservoir());

        var deleted = await reservoirService.DeleteAsync(reservoir.Id);
        var savedReservoir = await reservoirService.GetByIdAsync(reservoir.Id);

        Assert.That(deleted, Is.True);
        Assert.That(savedReservoir, Is.Null);
    }

    private static Reservoir CreateTestReservoir()
    {
        return new Reservoir
        {
            Name = "Жребчево",
            Location = "Област Стара Загора",
            NearbyTown = "Нова Загора",
            AreaSquareKm = 25,
            VolumeMillionCubicMeters = 400,
            Purpose = "Напояване и риболов",
            FishTypes = "Шаран, бяла риба, костур",
            IsFishingAllowed = true,
            TourismInfo = "Подходящ за риболов, разходки и почивка край водата."
        };
    }
}
