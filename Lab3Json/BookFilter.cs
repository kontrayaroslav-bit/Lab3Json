namespace Lab3Json.Models;

public record BookFilter(
    string? Keyword = null,
    string? Genre = null,
    int? YearFrom = null,
    int? YearTo = null,
    bool OnlyAvailable = false);
