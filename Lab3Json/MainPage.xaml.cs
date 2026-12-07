using System.Collections.ObjectModel;
using System.Text.Json;
using Lab3Json.Models;
using Lab3Json.Services;

namespace Lab3Json;

public partial class MainPage : ContentPage
{
    private const string AllGenres = "(усі жанри)";

    private readonly JsonBookRepository _repo = new();

    private List<Book> _all = new();                       
    private readonly ObservableCollection<Book> _view = new(); 
    private string? _path;

    public MainPage()
    {
        InitializeComponent();
        BookTable.ItemsSource = _view;
        GenrePicker.ItemsSource = new List<string> { AllGenres };
        GenrePicker.SelectedIndex = 0;
    }


    private async void OnOpenClicked(object? sender, EventArgs e)
    {
        var jsonType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".json" } },
            { DevicePlatform.MacCatalyst, new[] { "json" } },
            { DevicePlatform.Android, new[] { "application/json" } },
            { DevicePlatform.iOS, new[] { "public.json" } }
        });

        var file = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Оберіть JSON-файл",
            FileTypes = jsonType
        });

        if (file != null)
            await LoadFileAsync(file.FullPath);
    }

    private async void OnOpenSampleClicked(object? sender, EventArgs e)
    {
        string target = Path.Combine(FileSystem.CacheDirectory, "books.json");
        using (var src = await FileSystem.OpenAppPackageFileAsync("books.json"))
        using (var dst = File.Create(target))
            await src.CopyToAsync(dst);

        await LoadFileAsync(target);
    }

    private async Task LoadFileAsync(string path)
    {
        try
        {
            _all = _repo.Load(path);         
        }
        catch (JsonException ex)
        {
            await DisplayAlert("Помилка", "Файл має неправильний формат JSON:\n" + ex.Message, "OK");
            return;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", "Не вдалося прочитати файл:\n" + ex.Message, "OK");
            return;
        }

        _path = path;
        FileLabel.Text = "Файл: " + path;
        RefreshGenres();
        ApplyFilter();
        StatusLabel.Text = $"Файл завантажено. Книг: {_all.Count}.";
    }


    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_all.Count == 0)
        {
            await DisplayAlert("Увага", "Список порожній, зберігати нічого.", "OK");
            return;
        }

        string output = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            $"books_{DateTime.Now:yyyyMMdd_HHmmss}.json");

        try
        {
            _repo.Save(output, _all);           
        }
        catch (Exception ex)
        {
            await DisplayAlert("Помилка", "Не вдалося зберегти файл:\n" + ex.Message, "OK");
            return;
        }

        StatusLabel.Text = "Збережено: " + output;
        await DisplayAlert("Готово", "Дані збережено у новий файл:\n" + output +
                                     "\nПочатковий файл не змінено.", "OK");
    }


    private async void OnAddClicked(object? sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new BookEditPage(null, book =>
        {
            book.Id = _all.Count == 0 ? 1 : _all.Max(b => b.Id) + 1;
            _all.Add(book);
            RefreshGenres();
            ApplyFilter();
            StatusLabel.Text = $"Додано: {book.Title}.";
        }));
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        if (BookTable.SelectedItem is not Book selected)
        {
            await DisplayAlert("Увага", "Спочатку виберіть книгу в таблиці.", "OK");
            return;
        }

        int id = selected.Id;
        await Navigation.PushModalAsync(new BookEditPage(selected.Clone(), edited =>
        {
            int index = _all.FindIndex(b => b.Id == id);
            if (index >= 0)
            {
                edited.Id = id;
                _all[index] = edited;
            }
            RefreshGenres();
            ApplyFilter();
            StatusLabel.Text = $"Змінено: {edited.Title}.";
        }));
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (BookTable.SelectedItem is not Book selected)
        {
            await DisplayAlert("Увага", "Спочатку виберіть книгу в таблиці.", "OK");
            return;
        }

        bool yes = await DisplayAlert("Підтвердження",
            $"Видалити книгу «{selected.Title}»?", "Так", "Ні");
        if (!yes) return;

        _all.RemoveAll(b => b.Id == selected.Id);
        RefreshGenres();
        ApplyFilter();
        StatusLabel.Text = $"Видалено: {selected.Title}.";
    }


    private async void OnSearchClicked(object? sender, EventArgs e)
    {
        if (!TryReadYears(out _, out _))
        {
            await DisplayAlert("Помилка", "Рік має бути цілим числом.", "OK");
            return;
        }
        ApplyFilter();
        StatusLabel.Text = $"Знайдено книг: {_view.Count} (усього в списку: {_all.Count}).";
    }

    private void OnClearClicked(object? sender, EventArgs e)
    {
        KeywordEntry.Text = "";
        YearFromEntry.Text = "";
        YearToEntry.Text = "";
        AvailableSwitch.IsToggled = false;
        GenrePicker.SelectedIndex = 0;
        ApplyFilter();
        StatusLabel.Text = $"Умови пошуку очищено. Книг: {_view.Count}.";
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Book b)
            StatusLabel.Text = $"Вибрано: {b.Title} ({b.Author}).";
    }

    private void ApplyFilter()
    {
        TryReadYears(out int? from, out int? to);

        string? genre = GenrePicker.SelectedItem as string;
        if (genre == AllGenres) genre = null;

        var filter = new BookFilter(KeywordEntry.Text, genre, from, to, AvailableSwitch.IsToggled);

        _view.Clear();
        foreach (var b in BookSearch.Apply(_all, filter))
            _view.Add(b);
    }

    private bool TryReadYears(out int? from, out int? to)
    {
        from = null; to = null;
        bool ok = true;

        if (!string.IsNullOrWhiteSpace(YearFromEntry.Text))
        {
            if (int.TryParse(YearFromEntry.Text.Trim(), out int f)) from = f; else ok = false;
        }
        if (!string.IsNullOrWhiteSpace(YearToEntry.Text))
        {
            if (int.TryParse(YearToEntry.Text.Trim(), out int t)) to = t; else ok = false;
        }
        return ok;
    }

    private void RefreshGenres()
    {
        string? previous = GenrePicker.SelectedItem as string;

        var genres = _all.Select(b => b.Genre).Where(g => !string.IsNullOrWhiteSpace(g))
                         .Distinct().OrderBy(g => g).ToList();
        genres.Insert(0, AllGenres);

        GenrePicker.ItemsSource = genres;
        int index = previous != null ? genres.IndexOf(previous) : 0;
        GenrePicker.SelectedIndex = index >= 0 ? index : 0;
    }


    private async void OnExitClicked(object? sender, EventArgs e)
    {
        bool yes = await DisplayAlert("Підтвердження",
            "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
        if (yes)
            Application.Current?.Quit();
    }

    private async void OnAboutClicked(object? sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new AboutPage());
    }
}
