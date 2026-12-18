using readingtracker_project.Models;
using readingtracker_project.ViewModels;

namespace readingtracker_project
{
    public partial class SearchPage : ContentPage
    {
        private SearchViewModel _viewmodel;

        public SearchPage() {
            InitializeComponent();
            _viewmodel = new SearchViewModel();
            BindingContext = _viewmodel;
        }

        // I added this so pressing enter also searches, not only the button
        private async void SearchEntry_Completed(object? sender, EventArgs e) {
            await _viewmodel.SearchBooks();
        }

        // when you tap a book I open the details page and send the book with it
        private async void ResultsList_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
            if (e.CurrentSelection.FirstOrDefault() is BookSearchResult selectedBook) {
                var parameters = new Dictionary<string, object>
                {
                    { "book", selectedBook }
                };
                await Shell.Current.GoToAsync(nameof(BookDetailsPage), parameters);

                // I clear the selection so the same book can be tapped again later
                ResultsList.SelectedItem = null;
            }
        }

        private async void Settings_Clicked(object? sender, EventArgs e) {
            await Shell.Current.GoToAsync(nameof(SettingsPage));
        }
    }
}
