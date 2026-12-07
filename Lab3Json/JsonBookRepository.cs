using System.Text.Encodings.Web;
using System.Text.Json;
using Lab3Json.Models;

namespace Lab3Json.Services;

public class JsonBookRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                                 
        PropertyNameCaseInsensitive = true,                     
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,     
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   
    };

    public List<Book> Load(string path)
    {
        using var stream = File.OpenRead(path);
        var list = JsonSerializer.Deserialize<List<Book>>(stream, Options);
        return list ?? throw new JsonException("Файл не містить списку книг.");
    }

    public void Save(string path, IEnumerable<Book> books)
    {
        using var stream = File.Create(path);
        JsonSerializer.Serialize(stream, books.ToList(), Options);
    }

    public string ToJson(IEnumerable<Book> books) => JsonSerializer.Serialize(books.ToList(), Options);
}
