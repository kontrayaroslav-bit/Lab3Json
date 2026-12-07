using Lab3Json.Models;

namespace Lab3Json;

public partial class BookEditPage : ContentPage
{
    private readonly Action<Book> _onSaved;

    public BookEditPage(Book? existing, Action<Book> onSaved)
    {
        InitializeComponent();
        _onSaved = onSaved;

        if (existing == null)
        {
            HeaderLabel.Text = "Додавання книги";
            AvailableSwitch.IsToggled = true;
        }
        else
        {
            HeaderLabel.Text = "Редагування книги";
            TitleEntry.Text = existing.Title;
            AuthorEntry.Text = existing.Author;
            GenreEntry.Text = existing.Genre;
            YearEntry.Text = existing.Year.ToString();
            PagesEntry.Text = existing.Pages.ToString();
            AvailableSwitch.IsToggled = existing.IsAvailable;
        }
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        string title = (TitleEntry.Text ?? "").Trim();
        string author = (AuthorEntry.Text ?? "").Trim();
        string genre = (GenreEntry.Text ?? "").Trim();

        if (title.Length == 0 || author.Length == 0 || genre.Length == 0)
        {
            ErrorLabel.Text = "Заповніть назву, автора і жанр.";
            return;
        }
        if (!int.TryParse(YearEntry.Text?.Trim(), out int year) || year < 1000 || year > DateTime.Now.Year + 1)
        {
            ErrorLabel.Text = $"Рік має бути числом від 1000 до {DateTime.Now.Year + 1}.";
            return;
        }
        if (!int.TryParse(PagesEntry.Text?.Trim(), out int pages) || pages <= 0)
        {
            ErrorLabel.Text = "Кількість сторінок має бути додатним числом.";
            return;
        }

        _onSaved(new Book
        {
            Title = title,
            Author = author,
            Genre = genre,
            Year = year,
            Pages = pages,
            IsAvailable = AvailableSwitch.IsToggled
        });

        await Navigation.PopModalAsync();
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
