using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Library_1;

public class JsonBookRepository : IBookRepository
{
    private readonly string _filePath;

    private static readonly JsonSerializerOptions jsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonBookRepository(string filePath)
    {
        _filePath = filePath;
    }
    public List<Book> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Book>();
        }
        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Book>();
        }
        return JsonSerializer.Deserialize<List<Book>>(json, jsonOptions) ?? new List<Book>();
    }

    public void Save(IEnumerable<Book> books)
    {
        string json = JsonSerializer.Serialize(books, jsonOptions);
        File.WriteAllText(_filePath, json);
    }
}