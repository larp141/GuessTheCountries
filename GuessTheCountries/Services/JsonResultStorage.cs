using GuessTheCountries.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace GuessTheCountries.Services;

public class JsonResultStorage : IResultStorage
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public JsonResultStorage()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "GuessTheCountries");
        _filePath = Path.Combine(folder, "results.json");
    }

    public List<GameResult> Load()
    {
        if (!File.Exists(_filePath))
            return [];

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<GameResult>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public void Save(List<GameResult> results)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        var json = JsonSerializer.Serialize(results, Options);
        File.WriteAllText(_filePath, json);
    }
}
