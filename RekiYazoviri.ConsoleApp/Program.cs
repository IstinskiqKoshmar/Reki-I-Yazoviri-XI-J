using RekiYazoviri.Data;
using RekiYazoviri.Domain.Entities;
using RekiYazoviri.Services;

namespace RekiYazoviri.ConsoleApp;

public static class Program
{
    public static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var databasePath = Path.Combine(Environment.CurrentDirectory, "rivers_reservoirs.db");
        using var context = DatabaseFactory.CreateSqliteContext(databasePath);

        var riverService = new RiverService(context);
        var reservoirService = new ReservoirService(context);
        var alertService = new WaterAlertService(context);

        var isRunning = true;
        while (isRunning)
        {
            PrintMenu();
            var choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    await ShowRiversAsync(riverService);
                    break;
                case "2":
                    await ShowReservoirsAsync(reservoirService);
                    break;
                case "3":
                    await ShowActiveAlertsAsync(alertService);
                    break;
                case "4":
                    await SearchRiverAsync(riverService);
                    break;
                case "5":
                    await AddRiverAsync(riverService);
                    break;
                case "6":
                    await EditReservoirPurposeAsync(reservoirService);
                    break;
                case "7":
                    await DeleteRiverAsync(riverService);
                    break;
                case "0":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Невалиден избор. Опитайте отново.");
                    break;
            }

            if (isRunning)
            {
                if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
                {
                    Console.WriteLine();
                    Console.WriteLine("Натиснете Enter за продължение...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("======================================");
        Console.WriteLine("          РЕКИ И ЯЗОВИРИ");
        Console.WriteLine("======================================");
        Console.WriteLine("1. Списък с реки");
        Console.WriteLine("2. Списък с язовири");
        Console.WriteLine("3. Активни предупреждения");
        Console.WriteLine("4. Търсене на река по име");
        Console.WriteLine("5. Добавяне на нова река");
        Console.WriteLine("6. Редакция на предназначение на язовир");
        Console.WriteLine("7. Изтриване на река");
        Console.WriteLine("0. Изход");
        Console.Write("Избор: ");
    }

    private static async Task ShowRiversAsync(RiverService riverService)
    {
        var rivers = await riverService.GetAllAsync();
        Console.WriteLine("Реки в България:");

        foreach (var river in rivers)
        {
            Console.WriteLine($"{river.Id}. {river.Name} - {river.LengthKm} км - ниво: {river.WaterLevelStatus}");
            Console.WriteLine($"   Извор: {river.Source}");
            Console.WriteLine($"   Минава през: {river.FlowsThroughCities}");
            Console.WriteLine($"   Влива се в: {river.FlowsInto}");
            Console.WriteLine($"   Описание: {river.Description}");
        }
    }

    private static async Task ShowReservoirsAsync(ReservoirService reservoirService)
    {
        var reservoirs = await reservoirService.GetAllAsync();
        Console.WriteLine("Язовири в България:");

        foreach (var reservoir in reservoirs)
        {
            var fishing = reservoir.IsFishingAllowed ? "разрешен" : "ограничен";
            Console.WriteLine($"{reservoir.Id}. {reservoir.Name} - {reservoir.Location}, близо до {reservoir.NearbyTown}");
            Console.WriteLine($"   Площ: {reservoir.AreaSquareKm} кв.км | Обем: {reservoir.VolumeMillionCubicMeters} млн. куб.м");
            Console.WriteLine($"   Предназначение: {reservoir.Purpose}");
            Console.WriteLine($"   Риболов: {fishing}; видове: {reservoir.FishTypes}");
            Console.WriteLine($"   Туризъм: {reservoir.TourismInfo}");
        }
    }

    private static async Task ShowActiveAlertsAsync(WaterAlertService alertService)
    {
        var alerts = await alertService.GetActiveAlertsAsync();
        Console.WriteLine("Активни предупреждения:");

        foreach (var alert in alerts)
        {
            Console.WriteLine($"{alert.AlertLevel}: {alert.ObjectType} {alert.ObjectName} - {alert.Region}");
            Console.WriteLine($"   {alert.Message}");
            Console.WriteLine($"   Дата: {alert.IssuedAt:dd.MM.yyyy HH:mm}");
        }
    }

    private static async Task SearchRiverAsync(RiverService riverService)
    {
        Console.Write("Въведете име или част от име: ");
        var name = Console.ReadLine() ?? string.Empty;
        var rivers = await riverService.SearchByNameAsync(name);

        if (rivers.Count == 0)
        {
            Console.WriteLine("Няма намерени реки.");
            return;
        }

        foreach (var river in rivers)
        {
            Console.WriteLine($"{river.Id}. {river.Name} - {river.Region} - {river.WaterLevelStatus}");
        }
    }

    private static async Task AddRiverAsync(RiverService riverService)
    {
        var river = new River
        {
            Name = ReadRequired("Име"),
            Source = ReadRequired("Извор"),
            FlowsThroughCities = ReadRequired("Градове, през които минава"),
            FlowsInto = ReadRequired("Влива се в"),
            LengthKm = ReadDecimal("Дължина в км"),
            Region = ReadRequired("Регион"),
            WaterLevelStatus = ReadRequired("Водно ниво"),
            Description = ReadRequired("Описание")
        };

        await riverService.CreateAsync(river);
        Console.WriteLine($"Реката {river.Name} е добавена успешно.");
    }

    private static async Task EditReservoirPurposeAsync(ReservoirService reservoirService)
    {
        var id = ReadInt("ID на язовир");
        var reservoir = await reservoirService.GetByIdAsync(id);

        if (reservoir is null)
        {
            Console.WriteLine("Няма язовир с такова ID.");
            return;
        }

        Console.WriteLine($"Текущо предназначение: {reservoir.Purpose}");
        reservoir.Purpose = ReadRequired("Ново предназначение");

        var updated = await reservoirService.UpdateAsync(reservoir);
        Console.WriteLine(updated
            ? "Язовирът е обновен успешно."
            : "Редакцията не беше извършена.");
    }

    private static async Task DeleteRiverAsync(RiverService riverService)
    {
        var id = ReadInt("ID на река");
        var deleted = await riverService.DeleteAsync(id);
        Console.WriteLine(deleted
            ? "Реката е изтрита успешно."
            : "Няма река с такова ID.");
    }

    private static string ReadRequired(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            var value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Полето е задължително.");
        }
    }

    private static int ReadInt(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (int.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Моля, въведете цяло число.");
        }
    }

    private static decimal ReadDecimal(string label)
    {
        while (true)
        {
            Console.Write($"{label}: ");
            if (decimal.TryParse(Console.ReadLine(), out var value))
            {
                return value;
            }

            Console.WriteLine("Моля, въведете число.");
        }
    }
}
