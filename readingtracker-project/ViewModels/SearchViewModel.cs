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

        private const string CacheFileName = "search_cache.json";
        // after this many hours I download the search again so the results are not too old
        private const int CacheHours = 24;
        // I only keep the newest searches so the file doesnt get too big
        private const int MaxSavedSearches = 30;

        // the saved searches, the key is the search text in small letters
        private Dictionary<string, CachedSearch> _cache = new();
        private bool _cacheLoaded = false;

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

            // I use small letters for the key so "The Hobbit" and "the hobbit" are the same search
            string query = SearchText.Trim().ToLower();

            try {
                IsBusy = true;
                ErrorMessage = "";
                StatusMessage = "";

                await LoadCache();

                // if I did the same search not long ago I just use the saved results and dont download again
                if (_cache.TryGetValue(query, out CachedSearch? saved) && DateTime.Now - saved.SavedAt < TimeSpan.FromHours(CacheHours)) {
                    ShowResults(saved);
                    StatusMessage += $" (saved at {saved.SavedAt:HH:mm})";
                    return;
                }

                // the title can have spaces in it, so I used EscapeDataString to make it work in the link
                string title = Uri.EscapeDataString(SearchText.Trim());
                string url = $"{SearchUrl}?title={title}&fields={Fields}&limit={Limit}";

                using var response = await App.Http.GetAsync(url);

                if (!response.IsSuccessStatusCode) {
                    if (!ShowOldResults(query))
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

                // I save the results with the time, so the next time I can use them again
                CachedSearch newSearch = new CachedSearch
                {
                    Query = query,
                    SavedAt = DateTime.Now,
                    NumFound = data.NumFound,
                    Results = data.Docs
                };
                _cache[query] = newSearch;
                await SaveCache();

                ShowResults(newSearch);
            }
            catch (Exception) {
                if (!ShowOldResults(query))
                    ErrorMessage = "Could not search right now. Check your internet connection and try again.";
            }
            finally {
                IsBusy = false;
            }
        }

        // when the download doesnt work I show the old saved results if I have them,
        // so the app still works without internet (the project brief asks for this)
        private bool ShowOldResults(string query) {
            if (_cache.TryGetValue(query, out CachedSearch? saved)) {
                ShowResults(saved);
                ErrorMessage = $"No connection, these results were saved on {saved.SavedAt:dd MMM HH:mm}";
                return true;
            }
            return false;
        }

        // I make a new list here so the page shows the new books
        private void ShowResults(CachedSearch search) {
            Results = new ObservableCollection<BookSearchResult>(search.Results);

            if (search.NumFound > search.Results.Count)
                StatusMessage = $"Showing {search.Results.Count} of {search.NumFound} results";
            else
                StatusMessage = $"Found {search.Results.Count} books";
        }

        // here I load the saved searches from the file, only the first time
        private async Task LoadCache() {
            if (_cacheLoaded)
                return;
            _cacheLoaded = true;

            try {
                string path = Path.Combine(FileSystem.Current.AppDataDirectory, CacheFileName);
                if (File.Exists(path)) {
                    string json = await File.ReadAllTextAsync(path);
                    List<CachedSearch>? searches = JsonSerializer.Deserialize<List<CachedSearch>>(json);
                    if (searches != null) {
                        foreach (CachedSearch search in searches) {
                            // I skip the broken ones
                            if (search != null && search.Query != null && search.Results != null) {
                                search.Results.RemoveAll(r => r == null);
                                _cache[search.Query] = search;
                            }
                        }
                    }
                }
            }
            catch (Exception) {
                // if the file is broken I just start with no saved searches, it is only a cache
                _cache = new Dictionary<string, CachedSearch>();
            }
        }

        // here I save the searches to the file
        private async Task SaveCache() {
            try {
                List<CachedSearch> searches = new List<CachedSearch>(_cache.Values);

                // newest first, then I throw away the oldest ones
                searches.Sort(CompareNewestFirst);
                while (searches.Count > MaxSavedSearches) {
                    _cache.Remove(searches[searches.Count - 1].Query);
                    searches.RemoveAt(searches.Count - 1);
                }

                string json = JsonSerializer.Serialize(searches);
                string path = Path.Combine(FileSystem.Current.AppDataDirectory, CacheFileName);
                await File.WriteAllTextAsync(path, json);
            }
            catch (Exception) {
                // if the cache doesnt save the search still works, so I dont show an error here
            }
        }

        private int CompareNewestFirst(CachedSearch first, CachedSearch second) {
            return second.SavedAt.CompareTo(first.SavedAt);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        // this tells the page that something changed (I took it from the lecture notes)
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
