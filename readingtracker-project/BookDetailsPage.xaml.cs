using readingtracker_project.Models;

namespace readingtracker_project;

// the search page sends me the book that was tapped with the key "book"
[QueryProperty(nameof(SearchResult), "book")]
public partial class BookDetailsPage : ContentPage
{
    private bool _isDownloading = false;
    private bool _hasCover = false;

    public BookSearchResult? SearchResult { get; set; }

    // I use this to show the loading circle while the cover downloads
    public bool IsDownloading
    {
        get => _isDownloading;
        set
        {
            if (_isDownloading != value) {
                _isDownloading = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotDownloading));
            }
        }
    }

    public bool IsNotDownloading => !IsDownloading;

    public BookDetailsPage()
    {
        InitializeComponent();
    }

    // the book is not there yet in the constructor so I set everything up here
    protected override async void OnAppearing() {
        base.OnAppearing();

        if (SearchResult == null)
            return;

        BindingContext = SearchResult;
        Title = SearchResult.Title;

        // I load the library first so I know if this book is already in it
        await App.Library.LoadBooks();
        UpdateAddButton();

        // I only download the cover the first time the page shows
        if (!_hasCover)
            await LoadCover();
    }

    // if the book is already in the library I turn the button off
    private void UpdateAddButton() {
        if (SearchResult != null && App.Library.HasBook(SearchResult.Key)) {
            AddButton.Text = "Already in My Library";
            AddButton.IsEnabled = false;
        }
        else {
            AddButton.Text = "Add to My Library";
            AddButton.IsEnabled = true;
        }
    }

    // here I add the book to my library, every new book starts as Want to Read
    private async void AddButton_Clicked(object? sender, EventArgs e) {
        if (SearchResult == null)
            return;

        await App.Library.LoadBooks();

        if (App.Library.HasBook(SearchResult.Key)) {
            await DisplayAlertAsync("Already added", "This book is already in your library.", "OK");
            return;
        }

        var book = new LibraryBook
        {
            Key = SearchResult.Key,
            Title = SearchResult.Title,
            Author = SearchResult.AuthorText,
            FirstPublishYear = SearchResult.FirstPublishYear,
            CoverId = SearchResult.CoverId,
            Status = LibraryBook.WantToRead,
            DateAdded = DateTime.Now
        };

        await App.Library.AddBook(book);
        UpdateAddButton();

        // the button jumps a bit so you can see something happened
        await AddButton.ScaleToAsync(1.15, 150);
        await AddButton.ScaleToAsync(1, 150);

        await DisplayAlertAsync("Added", $"{book.Title} was added to your library.", "OK");
    }

    // here I download the cover myself with the HttpClient from App (like in lab 8)
    private async Task LoadCover() {
        if (SearchResult == null)
            return;

        // the cover starts invisible and then fades in (animations from week 4)
        CoverImage.Opacity = 0;

        if (SearchResult.CoverId == null) {
            CoverImage.Source = "no_cover.png";
            _hasCover = true;
        }
        else {
            IsDownloading = true;
            try {
                byte[] data = await App.Http.GetByteArrayAsync(SearchResult.LargeCoverUrl);
                CoverImage.Source = ImageSource.FromStream(() => new MemoryStream(data));
                _hasCover = true;
            }
            catch (Exception) {
                // if the download doesnt work I just show my own picture
                CoverImage.Source = "no_cover.png";
            }
            finally {
                IsDownloading = false;
            }
        }

        await CoverImage.FadeToAsync(1, 400);
    }

    private async void Back_Clicked(object? sender, EventArgs e) {
        await Shell.Current.GoToAsync("..");
    }

    // I remember if the page was wide last time, so I only change the grid when it really changes
    private bool? _isWide;

    // on a wide window (like Windows) the cover goes on the left and the text on the right,
    // on a phone everything is under each other (same idea as the stretch goal in lab 8)
    protected override void OnSizeAllocated(double width, double height) {
        base.OnSizeAllocated(width, height);

        bool isWide = width > 700;
        if (isWide == _isWide)
            return;
        _isWide = isWide;

        MainGrid.RowDefinitions.Clear();
        MainGrid.ColumnDefinitions.Clear();

        if (isWide) {
            MainGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
            MainGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
            Grid.SetRow(CoverArea, 0);
            Grid.SetColumn(CoverArea, 0);
            Grid.SetRow(InfoStack, 0);
            Grid.SetColumn(InfoStack, 1);
        }
        else {
            MainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            MainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetRow(CoverArea, 0);
            Grid.SetColumn(CoverArea, 0);
            Grid.SetRow(InfoStack, 1);
            Grid.SetColumn(InfoStack, 0);
        }
    }
}
