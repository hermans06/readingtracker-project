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
    }
}
