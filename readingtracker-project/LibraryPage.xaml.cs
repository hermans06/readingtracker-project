namespace readingtracker_project
{
    public partial class LibraryPage : ContentPage
    {
        public LibraryPage()
        {
            InitializeComponent();

            // the library is in App, so the details page can add books to the same list
            BindingContext = App.Library;
        }

        // I load the saved books when the page shows (it only really loads the first time)
        protected override async void OnAppearing() {
            base.OnAppearing();
            await App.Library.LoadBooks();
        }
    }
}
