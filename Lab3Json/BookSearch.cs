using Lab3Json.Models;

namespace Lab3Json.Services;

public static class BookSearch
{
    public static IEnumerable<Book> ByKeyword(IEnumerable<Book> books, string keyword) =>
        books.Where(b => b.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                      || b.Author.Contains(keyword, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<Book> ByGenre(IEnumerable<Book> books, string genre) =>
        books.Where(b => string.Equals(b.Genre, genre, StringComparison.OrdinalIgnoreCase));

    public static IEnumerable<Book> ByYearRange(IEnumerable<Book> books, int? from, int? to) =>
        books.Where(b => (from == null || b.Year >= from) && (to == null || b.Year <= to));

    public static IEnumerable<Book> OnlyAvailable(IEnumerable<Book> books) =>
        books.Where(b => b.IsAvailable);

    public static List<Book> Apply(IEnumerable<Book> books, BookFilter f)
    {
        var query = books;

        if (!string.IsNullOrWhiteSpace(f.Keyword)) query = ByKeyword(query, f.Keyword.Trim());
        if (!string.IsNullOrWhiteSpace(f.Genre))   query = ByGenre(query, f.Genre);
        if (f.YearFrom != null || f.YearTo != null) query = ByYearRange(query, f.YearFrom, f.YearTo);
        if (f.OnlyAvailable)                        query = OnlyAvailable(query);

        return query.OrderBy(b => b.Id).ToList();
    }
}
