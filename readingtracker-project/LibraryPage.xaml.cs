using readingtracker_project.Models;
using readingtracker_project.ViewModels;

namespace readingtracker_project
{
    public partial class LibraryPage : ContentPage
    {
        public LibraryPage()
        {
            InitializeComponent();

            // I put the options in the Picker before the binding so it starts on "All books"
            FilterPicker.ItemsSource = LibraryViewModel.FilterOptions;

            // the library is in App, so the details page can add books to the same list
            BindingContext = App.Library;
        }

        // I load the saved books when the page shows (it only really loads the first time)
        protected override async void OnAppearing() {
            base.OnAppearing();
            await App.Library.LoadBooks();
        }

        // when you tap a book I open the page where you can update it
        private async void BooksList_SelectionChanged(object? sender, SelectionChangedEventArgs e) {
            if (e.CurrentSelection.FirstOrDefault() is LibraryBook selectedBook) {
                var parameters = new Dictionary<string, object>
                {
                    { "book", selectedBook }
                };
                await Shell.Current.GoToAsync(nameof(LibraryBookPage), parameters);

                // I clear the selection so the same book can be tapped again later
                BooksList.SelectedItem = null;
            }
        }

        private async void Settings_Clicked(object? sender, EventArgs e) {
            await Shell.Current.GoToAsync(nameof(SettingsPage));
        }
    }
}
