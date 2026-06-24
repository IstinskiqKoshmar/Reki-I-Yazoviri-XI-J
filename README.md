# РЕКИ И ЯЗОВИРИ

Информационно C# приложение за реки, язовири, водни нива, предупреждения, риболов и туризъм в България.

## Технологии

- C# / .NET 8
- Entity Framework Core ORM
- SQLite SQL база данни
- NUnit тестове

## Структура

- `RekiYazoviri.Domain` - модели на таблиците.
- `RekiYazoviri.Data` - DbContext, Code First конфигурация и начални данни.
- `RekiYazoviri.Services` - CRUD логика.
- `RekiYazoviri.ConsoleApp` - зареждащо се конзолно приложение с меню.
- `RekiYazoviri.Tests` - тестове за CRUD операциите и активните предупреждения.
- `database/schema_and_seed.sql` - SQL скрипт за таблици и начални записи.

## Стартиране

```powershell
dotnet restore
dotnet run --project .\RekiYazoviri.ConsoleApp\RekiYazoviri.ConsoleApp.csproj
```

## Тестове

```powershell
dotnet test
```

## Покрити изисквания

- Многослойно приложение.
- Code First ORM с Entity Framework Core.
- 3 таблици: `Rivers`, `Reservoirs`, `WaterAlerts`.
- Всяка таблица има повече от 5 задължителни полета.
- Всяка таблица има поне 5 начални записа.
- CRUD операции за реки и язовири.
- NUnit тестове за CRUD операции върху реки и язовири.
- NUnit тестове за активните предупреждения.
