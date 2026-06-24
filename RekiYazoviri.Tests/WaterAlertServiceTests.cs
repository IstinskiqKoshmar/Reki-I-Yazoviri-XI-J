using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;
using RekiYazoviri.Services;

namespace RekiYazoviri.Tests;

public class WaterAlertServiceTests
{
    private WaterObjectsDbContext context = null!;
    private WaterAlertService alertService = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<WaterObjectsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new WaterObjectsDbContext(options);
        context.Database.EnsureCreated();
        alertService = new WaterAlertService(context);
    }

    [TearDown]
    public void TearDown()
    {
        context.Dispose();
    }

    [Test]
    public async Task GetActiveAlertsAsyncReturnsOnlyActiveAlerts()
    {
        var alerts = await alertService.GetActiveAlertsAsync();

        Assert.That(alerts, Is.Not.Empty);
        Assert.That(alerts.All(alert => alert.IsActive), Is.True);
    }

    [Test]
    public async Task CreateAsyncAddsWaterAlert()
    {
        var alert = new WaterAlert
        {
            ObjectName = "Тича",
            ObjectType = "Язовир",
            Region = "Шумен",
            AlertLevel = "Информация",
            Message = "Пробно предупреждение за тест на системата.",
            IssuedAt = new DateTime(2026, 6, 24, 10, 0, 0),
            IsActive = true
        };

        await alertService.CreateAsync(alert);
        var savedAlert = await alertService.GetByIdAsync(alert.Id);

        Assert.That(savedAlert, Is.Not.Null);
        Assert.That(savedAlert!.ObjectName, Is.EqualTo("Тича"));
    }
}
