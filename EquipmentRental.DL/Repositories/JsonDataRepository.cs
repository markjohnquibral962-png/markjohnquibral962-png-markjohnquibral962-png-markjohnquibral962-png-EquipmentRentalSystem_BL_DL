  using System.Text.Json;
using EquipmentRental.DL.Models;

namespace EquipmentRental.DL.Repositories;

/// <summary>Data Layer: reads and writes everything to one JSON file.</summary>
public class JsonDataRepository : IDataRepository
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public string Location { get; }

    public JsonDataRepository(string? filePath = null)
    {
        Location = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "EquipmentRentalSystem",
            "rental_data.json");
    }

    public AppData Load()
    {
        if (!File.Exists(Location))
        {
            var seed = CreateSeedData();
            Save(seed);
            return seed;
        }

        var json = File.ReadAllText(Location);
        return JsonSerializer.Deserialize<AppData>(json, Options) ?? new AppData();
    }

    public void Save(AppData data)
    {
        var folder = Path.GetDirectoryName(Location);
        if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

        // write to a temp file first so a crash can't corrupt the real one
        var temp = Location + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data, Options));
        File.Move(temp, Location, overwrite: true);
    }

    private static AppData CreateSeedData() => new()
    {
        Equipment = new List<Equipment>
        {
            new() { Id = 1, Name = "Power Drill",     Category = "Power Tools",  DailyRate = 250m,  TotalQuantity = 5, AvailableQuantity = 5, Condition = "Good" },
            new() { Id = 2, Name = "Concrete Mixer",  Category = "Construction", DailyRate = 900m,  TotalQuantity = 2, AvailableQuantity = 2, Condition = "Excellent" },
            new() { Id = 3, Name = "Projector",       Category = "Audio/Visual", DailyRate = 700m,  TotalQuantity = 3, AvailableQuantity = 3, Condition = "Good" },
            new() { Id = 4, Name = "PA Sound System", Category = "Event",        DailyRate = 1500m, TotalQuantity = 2, AvailableQuantity = 2, Condition = "Good" },
        }
    };
}
