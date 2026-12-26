using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using ConsoleApp2.Models;

namespace ConsoleApp2.Service;

internal class JsonFileStore<T> where T : BaseModel
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions options = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public JsonFileStore(string filePath)
    {
        _filePath = filePath;
        var dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }

    public List<T> LoadAll()
    {
        if (!File.Exists(_filePath))
        {
            return new List<T>();
        }
        var json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<T>();
        }
        return JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
    }

    public void SaveAll(List<T> items)
    {
        var json = JsonSerializer.Serialize(items, options);
        File.WriteAllText(_filePath, json);
    }
}




