using readingtracker_project.Models;

namespace readingtracker_project;

// the library page sends me the book that was tapped with the key "book"
[QueryProperty(nameof(Book), "book")]
public partial class LibraryBookPage : ContentPage
{
    private bool _loaded = false;

    public LibraryBook? Book { get; set; }

    public LibraryBookPage()
    {
        InitializeComponent();
        StatusPicker.ItemsSource = LibraryBook.StatusOptions;
    }

    // the book is not there yet in the constructor so I fill in the page here
    protected override void OnAppearing() {
        base.OnAppearing();

        // I only fill it in once, so your changes dont get reset
        if (_loaded || Book == null)
            return;
        _loaded = true;

        Title = Book.Title;
        CoverImage.Source = Book.CoverUrl;
        TitleLabel.Text = Book.Title;
        AuthorLabel.Text = Book.Author;
        YearLabel.Text = Book.YearText;

        StatusPicker.SelectedIndex = Array.IndexOf(LibraryBook.StatusOptions, Book.Status);
        CurrentPageEntry.Text = Book.CurrentPage > 0 ? Book.CurrentPage.ToString() : "";
        TotalPagesEntry.Text = Book.TotalPages > 0 ? Book.TotalPages.ToString() : "";
        UpdateProgressPreview();

        RatingStepper.Value = Book.Rating;
        RatingLabel.Text = LibraryBook.GetRatingText(Book.Rating);
        ReviewEditor.Text = Book.Review;
    }

    // I show the stars while you change the rating
    private void RatingStepper_ValueChanged(object? sender, ValueChangedEventArgs e) {
        RatingLabel.Text = LibraryBook.GetRatingText((int)e.NewValue);
    }

    // I update the progress bar while you type the pages so you can see it straight away
    private void Pages_TextChanged(object? sender, TextChangedEventArgs e) {
        UpdateProgressPreview();
    }

    private void UpdateProgressPreview() {
        int.TryParse(CurrentPageEntry.Text, out int current);
        int.TryParse(TotalPagesEntry.Text, out int total);

        if (total > 0 && current >= 0) {
            double progress = Math.Min(1.0, (double)current / total);
            ProgressPreview.Progress = progress;
            ProgressLabel.Text = $"{(int)(progress * 100)}% read";
        }
        else {
            ProgressPreview.Progress = 0;
            ProgressLabel.Text = "Type the total pages to see your progress";
        }
    }

    // here I check what you typed and save the changes to the library
    private async void Save_Clicked(object? sender, EventArgs e) {
        if (Book == null)
            return;

        // I check the page numbers first so wrong input doesnt break anything
        int currentPage = 0;
        int totalPages = 0;
        if (!string.IsNullOrWhiteSpace(CurrentPageEntry.Text) && !int.TryParse(CurrentPageEntry.Text, out currentPage)) {
            await DisplayAlertAsync("Wrong page", "The current page has to be a number.", "OK");
            return;
        }
        if (!string.IsNullOrWhiteSpace(TotalPagesEntry.Text) && !int.TryParse(TotalPagesEntry.Text, out totalPages)) {
            await DisplayAlertAsync("Wrong pages", "The total pages has to be a number.", "OK");
            return;
        }
        if (currentPage < 0 || totalPages < 0) {
            await DisplayAlertAsync("Wrong pages", "Pages can't be less than 0.", "OK");
            return;
        }
        if (totalPages > 0 && currentPage > totalPages) {
            await DisplayAlertAsync("Wrong pages", "The current page can't be bigger than the total pages.", "OK");
            return;
        }

        LibraryBook updatedBook = Book.Clone();
        updatedBook.CurrentPage = currentPage;
        updatedBook.TotalPages = totalPages;
        if (StatusPicker.SelectedIndex >= 0)
            updatedBook.Status = LibraryBook.StatusOptions[StatusPicker.SelectedIndex];
        updatedBook.Rating = (int)RatingStepper.Value;
        updatedBook.Review = (ReviewEditor.Text ?? "").Trim();

        // if you started reading I change Want to Read to Currently Reading
        if (updatedBook.Status == LibraryBook.WantToRead && currentPage > 0)
            updatedBook.Status = LibraryBook.CurrentlyReading;

        // if you read all the pages I mark the book as completed
        if (totalPages > 0 && currentPage == totalPages)
            updatedBook.Status = LibraryBook.Completed;

        // I keep the date when the book was finished, I will need it later for the statistics
        if (updatedBook.Status == LibraryBook.Completed) {
            if (updatedBook.DateFinished == null)
                updatedBook.DateFinished = DateTime.Now;
            if (updatedBook.TotalPages > 0)
                updatedBook.CurrentPage = updatedBook.TotalPages;
        }
        else {
            updatedBook.DateFinished = null;
        }

        await App.Library.ReplaceBook(Book, updatedBook);
        await Shell.Current.GoToAsync("..");
    }

    private async void Cancel_Clicked(object? sender, EventArgs e) {
        await Shell.Current.GoToAsync("..");
    }

    // I ask first so you dont remove a book by accident
    private async void Remove_Clicked(object? sender, EventArgs e) {
        if (Book == null)
            return;

        bool answer = await DisplayAlertAsync("Remove book", $"Do you want to remove {Book.Title} from your library?", "Yes", "No");
        if (answer) {
            await App.Library.RemoveBook(Book);
            await Shell.Current.GoToAsync("..");
        }
    }
}
