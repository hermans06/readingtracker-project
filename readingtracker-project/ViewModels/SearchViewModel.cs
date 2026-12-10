using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using readingtracker_project.Models;

namespace readingtracker_project.ViewModels
{
    // this class has everything for the search page
    public class SearchViewModel : INotifyPropertyChanged
    {
        private const string SearchUrl = "https://openlibrary.org/search.json";
        // I only ask for the info I need so the answer is smaller
        private const string Fields = "key,title,author_name,first_publish_year,cover_i,edition_count";
        private const int Limit = 20;

        private ObservableCollection<BookSearchResult> _results = new();
        private string _searchText = "";
        private bool _isBusy = false;
        private string _statusMessage = "";
        private string _errorMessage = "";

        public Command SearchCommand { get; }

        public ObservableCollection<BookSearchResult> Results
        {
            get => _results;
            set
            {
                if (_results != value) {
                    _results = value;
                    OnPropertyChanged();
                }
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value) {
                    _searchText = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value) {
                    _isBusy = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (_statusMessage != value) {
                    _statusMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value) {
                    _errorMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public SearchViewModel() {
            SearchCommand = new Command(async () => await SearchBooks());
        }

        // here I search for books by the title the user typed
        // it only runs when you press the button or enter, not after every letter
        public async Task SearchBooks() {
            // if a search is already running I dont start another one
            if (IsBusy)
                return;

            if (string.IsNullOrWhiteSpace(SearchText)) {
                ErrorMessage = "Please type a book title first";
                return;
            }

            try {
                IsBusy = true;
                ErrorMessage = "";
                StatusMessage = "";

                // the title can have spaces in it, so I used EscapeDataString to make it work in the link
                string title = Uri.EscapeDataString(SearchText.Trim());
                string url = $"{SearchUrl}?title={title}&fields={Fields}&limit={Limit}";

                using var response = await App.Http.GetAsync(url);

                if (!response.IsSuccessStatusCode) {
                    ErrorMessage = $"Search failed: {response.StatusCode}";
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();
                SearchResponse? data = JsonSerializer.Deserialize<SearchResponse>(json);

                if (data == null || data.Docs == null || data.Docs.Count == 0) {
                    Results = new ObservableCollection<BookSearchResult>();
                    StatusMessage = "No books found, try a different title";
                    return;
                }

                // I make a new list here so the page shows the new books
                Results = new ObservableCollection<BookSearchResult>(data.Docs);

                if (data.NumFound > data.Docs.Count)
                    StatusMessage = $"Showing {data.Docs.Count} of {data.NumFound} results";
                else
                    StatusMessage = $"Found {data.Docs.Count} books";
            }
            catch (Exception) {
                ErrorMessage = "Could not search right now. Check your internet connection and try again.";
            }
            finally {
                IsBusy = false;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        // this tells the page that something changed (I took it from the lecture notes)
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
