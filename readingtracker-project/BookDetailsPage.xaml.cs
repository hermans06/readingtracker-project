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

        // I only download the cover the first time the page shows
        if (!_hasCover)
            await LoadCover();
    }

    // here I download the cover myself with the HttpClient from App (like in lab 8)
    private async Task LoadCover() {
        if (SearchResult == null)
            return;

        if (SearchResult.CoverId == null) {
            CoverImage.Source = "no_cover.png";
            _hasCover = true;
            return;
        }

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

    private async void Back_Clicked(object? sender, EventArgs e) {
        await Shell.Current.GoToAsync("..");
    }
}
