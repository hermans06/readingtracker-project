using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using readingtracker_project.Models;

namespace readingtracker_project.ViewModels
{
    // this class has the whole library of the user
    // there is only one of it in App, so the search page and the library page use the same books
    public class LibraryViewModel : INotifyPropertyChanged
    {
        private const string FileName = "library.json";
        // I save the json with spaces so I can open the file and read it when I test (like in week 6)
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { WriteIndented = true };

        // all the books are kept here, the page shows them from Books
        private List<LibraryBook> _allBooks = new();
        private ObservableCollection<LibraryBook> _books = new();
        private string _errorMessage = "";

        public bool IsLoaded { get; private set; } = false;

        public ObservableCollection<LibraryBook> Books
        {
            get => _books;
            set
            {
                if (_books != value) {
                    _books = value;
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

        // I use this to show a message when there are no books yet
        public bool IsEmpty => _allBooks.Count == 0;

        public string CountText
        {
            get
            {
                if (_allBooks.Count == 1)
                    return "1 book in your library";

                return $"{_allBooks.Count} books in your library";
            }
        }

        private string GetFilePath() {
            return Path.Combine(FileSystem.Current.AppDataDirectory, FileName);
        }

        // here I load the library from the json file
        public async Task LoadBooks() {
            if (IsLoaded)
                return;

            string path = GetFilePath();
            string json = "";
            try {
                // the first time the app runs there is no file yet, so the library just stays empty
                if (File.Exists(path)) {
                    json = await File.ReadAllTextAsync(path);
                    List<LibraryBook>? books = JsonSerializer.Deserialize<List<LibraryBook>>(json);
                    if (books != null) {
                        FixMissingValues(books);
                        _allBooks = books;
                    }
                }
            }
            catch (Exception) {
                // the file is broken, so I start with an empty library instead of crashing
                // and I keep a copy of the broken file just in case
                _allBooks = new List<LibraryBook>();
                ErrorMessage = "Your saved library could not be loaded, so it was reset.";
                await SaveBrokenFile(json);
            }

            IsLoaded = true;
            ShowBooks();
        }

        // if something is missing in the file I put in a normal value so nothing crashes later
        private void FixMissingValues(List<LibraryBook> books) {
            books.RemoveAll(b => b == null);
            foreach (LibraryBook book in books) {
                if (book.Title == null)
                    book.Title = "";
                if (book.Author == null)
                    book.Author = "";
                if (book.Review == null)
                    book.Review = "";
                if (Array.IndexOf(LibraryBook.StatusOptions, book.Status) < 0)
                    book.Status = LibraryBook.WantToRead;
            }
        }

        private async Task SaveBrokenFile(string json) {
            try {
                string path = Path.Combine(FileSystem.Current.AppDataDirectory, "library_broken.json");
                await File.WriteAllTextAsync(path, json);
            }
            catch (Exception) {
                // not a big problem if this doesnt work
            }
        }

        // here I save the whole library to the json file
        public async Task SaveBooks() {
            try {
                string json = JsonSerializer.Serialize(_allBooks, _jsonOptions);
                await File.WriteAllTextAsync(GetFilePath(), json);
            }
            catch (Exception) {
                ErrorMessage = "Could not save your library.";
            }
        }

        // I check this so the same book doesnt get added two times
        public bool HasBook(string key) {
            foreach (LibraryBook book in _allBooks) {
                if (book.Key == key)
                    return true;
            }
            return false;
        }

        public async Task AddBook(LibraryBook book) {
            _allBooks.Add(book);
            ShowBooks();
            await SaveBooks();
        }

        // the book page gives me a changed copy and I put it where the old book was (like ReplaceAlbum in lab 8)
        public async Task ReplaceBook(LibraryBook oldBook, LibraryBook newBook) {
            int index = _allBooks.IndexOf(oldBook);
            if (index >= 0) {
                _allBooks[index] = newBook;
                ShowBooks();
                await SaveBooks();
            }
        }

        public async Task RemoveBook(LibraryBook book) {
            _allBooks.Remove(book);
            ShowBooks();
            await SaveBooks();
        }

        // I make a new list here so the page shows the changes
        private void ShowBooks() {
            Books = new ObservableCollection<LibraryBook>(_allBooks);
            OnPropertyChanged(nameof(IsEmpty));
            OnPropertyChanged(nameof(CountText));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        // this tells the page that something changed (I took it from the lecture notes)
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
