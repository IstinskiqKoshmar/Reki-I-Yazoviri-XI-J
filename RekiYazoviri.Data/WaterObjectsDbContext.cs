using Microsoft.EntityFrameworkCore;
using RekiYazoviri.Domain.Entities;

namespace RekiYazoviri.Data;

public class WaterObjectsDbContext : DbContext
{
    public WaterObjectsDbContext(DbContextOptions<WaterObjectsDbContext> options)
        : base(options)
    {
    }

    public DbSet<River> Rivers => Set<River>();

    public DbSet<Reservoir> Reservoirs => Set<Reservoir>();

    public DbSet<WaterAlert> WaterAlerts => Set<WaterAlert>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureRivers(modelBuilder);
        ConfigureReservoirs(modelBuilder);
        ConfigureWaterAlerts(modelBuilder);
        SeedData(modelBuilder);
    }

    private static void ConfigureRivers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<River>(entity =>
        {
            entity.ToTable("Rivers");
            entity.HasKey(river => river.Id);
            entity.Property(river => river.Name).HasMaxLength(80).IsRequired();
            entity.Property(river => river.Source).HasMaxLength(160).IsRequired();
            entity.Property(river => river.FlowsThroughCities).HasMaxLength(220).IsRequired();
            entity.Property(river => river.FlowsInto).HasMaxLength(120).IsRequired();
            entity.Property(river => river.LengthKm).HasPrecision(8, 2).IsRequired();
            entity.Property(river => river.Region).HasMaxLength(120).IsRequired();
            entity.Property(river => river.WaterLevelStatus).HasMaxLength(40).IsRequired();
            entity.Property(river => river.Description).HasMaxLength(700).IsRequired();
        });
    }

    private static void ConfigureReservoirs(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reservoir>(entity =>
        {
            entity.ToTable("Reservoirs");
            entity.HasKey(reservoir => reservoir.Id);
            entity.Property(reservoir => reservoir.Name).HasMaxLength(80).IsRequired();
            entity.Property(reservoir => reservoir.Location).HasMaxLength(160).IsRequired();
            entity.Property(reservoir => reservoir.NearbyTown).HasMaxLength(100).IsRequired();
            entity.Property(reservoir => reservoir.AreaSquareKm).HasPrecision(8, 2).IsRequired();
            entity.Property(reservoir => reservoir.VolumeMillionCubicMeters).HasPrecision(10, 2).IsRequired();
            entity.Property(reservoir => reservoir.Purpose).HasMaxLength(220).IsRequired();
            entity.Property(reservoir => reservoir.FishTypes).HasMaxLength(220).IsRequired();
            entity.Property(reservoir => reservoir.IsFishingAllowed).IsRequired();
            entity.Property(reservoir => reservoir.TourismInfo).HasMaxLength(700).IsRequired();
        });
    }

    private static void ConfigureWaterAlerts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WaterAlert>(entity =>
        {
            entity.ToTable("WaterAlerts");
            entity.HasKey(alert => alert.Id);
            entity.Property(alert => alert.ObjectName).HasMaxLength(100).IsRequired();
            entity.Property(alert => alert.ObjectType).HasMaxLength(40).IsRequired();
            entity.Property(alert => alert.Region).HasMaxLength(120).IsRequired();
            entity.Property(alert => alert.AlertLevel).HasMaxLength(40).IsRequired();
            entity.Property(alert => alert.Message).HasMaxLength(500).IsRequired();
            entity.Property(alert => alert.IssuedAt).IsRequired();
            entity.Property(alert => alert.IsActive).IsRequired();
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<River>().HasData(
            new River
            {
                Id = 1,
                Name = "Дунав",
                Source = "Планината Шварцвалд, Германия",
                FlowsThroughCities = "Видин, Лом, Оряхово, Свищов, Русе, Силистра",
                FlowsInto = "Черно море",
                LengthKm = 2857,
                Region = "Северна България",
                WaterLevelStatus = "Нормално",
                Description = "Дунав е най-голямата река, която минава покрай България, и е важен транспортен, стопански и природен коридор."
            },
            new River
            {
                Id = 2,
                Name = "Марица",
                Source = "Рила, Маричини езера",
                FlowsThroughCities = "Белово, Пазарджик, Пловдив, Димитровград, Свиленград",
                FlowsInto = "Егейско море",
                LengthKm = 472,
                Region = "Южна България",
                WaterLevelStatus = "Повишено",
                Description = "Марица е най-дългата река, която извира от България, и има важно значение за земеделието и градовете в Тракия."
            },
            new River
            {
                Id = 3,
                Name = "Искър",
                Source = "Рила",
                FlowsThroughCities = "Самоков, София, Нови Искър, Мездра",
                FlowsInto = "Дунав",
                LengthKm = 368,
                Region = "Западна и Северна България",
                WaterLevelStatus = "Нормално",
                Description = "Искър е най-дългата изцяло българска река и преминава през Искърското дефиле."
            },
            new River
            {
                Id = 4,
                Name = "Струма",
                Source = "Витоша",
                FlowsThroughCities = "Перник, Благоевград, Кресна, Сандански, Петрич",
                FlowsInto = "Егейско море",
                LengthKm = 415,
                Region = "Югозападна България",
                WaterLevelStatus = "Ниско",
                Description = "Струма е важна река за Югозападна България и е свързана с Кресненското дефиле и много природни забележителности."
            },
            new River
            {
                Id = 5,
                Name = "Арда",
                Source = "Родопите",
                FlowsThroughCities = "Рудозем, Мадан, Кърджали, Маджарово",
                FlowsInto = "Марица",
                LengthKm = 290,
                Region = "Родопи",
                WaterLevelStatus = "Нормално",
                Description = "Арда е една от най-красивите родопски реки и по течението и са изградени няколко големи язовира."
            });

        modelBuilder.Entity<Reservoir>().HasData(
            new Reservoir
            {
                Id = 1,
                Name = "Искър",
                Location = "Софийска област",
                NearbyTown = "Самоков",
                AreaSquareKm = 30,
                VolumeMillionCubicMeters = 655,
                Purpose = "Питейна вода, водоснабдяване, отдих",
                FishTypes = "Шаран, костур, бяла риба",
                IsFishingAllowed = true,
                TourismInfo = "Подходящ за разходки, риболов и почивка край водата."
            },
            new Reservoir
            {
                Id = 2,
                Name = "Кърджали",
                Location = "Източни Родопи",
                NearbyTown = "Кърджали",
                AreaSquareKm = 16,
                VolumeMillionCubicMeters = 539,
                Purpose = "Електроенергия, напояване, туризъм",
                FishTypes = "Сом, шаран, костур",
                IsFishingAllowed = true,
                TourismInfo = "Популярен район за лодки, снимки и почивка в Родопите."
            },
            new Reservoir
            {
                Id = 3,
                Name = "Батак",
                Location = "Западни Родопи",
                NearbyTown = "Батак",
                AreaSquareKm = 22,
                VolumeMillionCubicMeters = 310,
                Purpose = "Електроенергия, напояване, туризъм",
                FishTypes = "Пъстърва, костур, шаран",
                IsFishingAllowed = true,
                TourismInfo = "Известен с Цигов чарк, къмпинг места и планински туризъм."
            },
            new Reservoir
            {
                Id = 4,
                Name = "Доспат",
                Location = "Родопи",
                NearbyTown = "Доспат",
                AreaSquareKm = 18,
                VolumeMillionCubicMeters = 449,
                Purpose = "Електроенергия, риболов, отдих",
                FishTypes = "Пъстърва, шаран, костур",
                IsFishingAllowed = true,
                TourismInfo = "Едно от най-посещаваните места за риболов и почивка в планината."
            },
            new Reservoir
            {
                Id = 5,
                Name = "Копринка",
                Location = "Казанлъшка котловина",
                NearbyTown = "Казанлък",
                AreaSquareKm = 11.2m,
                VolumeMillionCubicMeters = 142,
                Purpose = "Напояване, риболов, туризъм",
                FishTypes = "Шаран, каракуда, бяла риба",
                IsFishingAllowed = true,
                TourismInfo = "Подходящ за пикник, разходка и посещение на Долината на тракийските царе."
            });

        modelBuilder.Entity<WaterAlert>().HasData(
            new WaterAlert
            {
                Id = 1,
                ObjectName = "Марица",
                ObjectType = "Река",
                Region = "Пловдив",
                AlertLevel = "Внимание",
                Message = "Повишено водно ниво в района на Пловдив. Препоръчва се повишено внимание край бреговете.",
                IssuedAt = new DateTime(2026, 6, 24, 8, 0, 0),
                IsActive = true
            },
            new WaterAlert
            {
                Id = 2,
                ObjectName = "Струма",
                ObjectType = "Река",
                Region = "Кресненско дефиле",
                AlertLevel = "Информация",
                Message = "Ниско водно ниво. Условията не са подходящи за някои водни дейности.",
                IssuedAt = new DateTime(2026, 6, 24, 8, 15, 0),
                IsActive = true
            },
            new WaterAlert
            {
                Id = 3,
                ObjectName = "Искър",
                ObjectType = "Язовир",
                Region = "Софийска област",
                AlertLevel = "Нормално",
                Message = "Нивото е в нормални граници. Районът е подходящ за посещение при спазване на правилата.",
                IssuedAt = new DateTime(2026, 6, 24, 8, 30, 0),
                IsActive = true
            },
            new WaterAlert
            {
                Id = 4,
                ObjectName = "Доспат",
                ObjectType = "Язовир",
                Region = "Родопи",
                AlertLevel = "Информация",
                Message = "Риболовът е разрешен само при спазване на местните правила и валиден билет.",
                IssuedAt = new DateTime(2026, 6, 24, 8, 45, 0),
                IsActive = true
            },
            new WaterAlert
            {
                Id = 5,
                ObjectName = "Арда",
                ObjectType = "Река",
                Region = "Кърджали",
                AlertLevel = "Нормално",
                Message = "Няма активни опасности за туристически посещения в посочения участък.",
                IssuedAt = new DateTime(2026, 6, 24, 9, 0, 0),
                IsActive = false
            });
    }
}
