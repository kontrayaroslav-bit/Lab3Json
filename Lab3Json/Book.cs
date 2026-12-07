using System.Text.Json.Serialization;

namespace Lab3Json.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Year { get; set; }
    public int Pages { get; set; }
    public bool IsAvailable { get; set; }

    [JsonIgnore]
    public string AvailableText => IsAvailable ? "Так" : "Ні";

    public Book Clone() => (Book)MemberwiseClone();
}
