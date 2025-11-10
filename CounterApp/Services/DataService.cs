using System.Text.Json;
using CounterApp.Models;
namespace CounterApp.Services;
public class DataService
{
    private static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "counters.json");
    public async Task<List<Counter>> LoadCountersAsync()
    {
        if (!File.Exists(FilePath))
            return new List<Counter>();
        var json = await File.ReadAllTextAsync(FilePath);
        return JsonSerializer.Deserialize<List<Counter>>(json) ?? new List<Counter>();
    }
    public async Task SaveCountersAsync(List<Counter> counters)
    {
        var json = JsonSerializer.Serialize(counters);
        await File.WriteAllTextAsync(FilePath, json);
    }
}