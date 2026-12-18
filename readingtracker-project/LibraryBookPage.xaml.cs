using readingtracker_project.Models;

namespace readingtracker_project;

// the library page sends me the book that was tapped with the key "book"
[QueryProperty(nameof(Book), "book")]
public partial class LibraryBookPage : ContentPage
{
    private bool _loaded = false;
    // the cover picture you picked on this page, it only gets used when you press Save
    private string _newCover = "";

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
        HistoryLabel.Text = Book.HistoryText;
    }

    // I show the stars while you change the rating
    private async void RatingStepper_ValueChanged(object? sender, ValueChangedEventArgs e) {
        RatingLabel.Text = LibraryBook.GetRatingText((int)e.NewValue);

        // the stars get a bit bigger and back, just to make it look nicer
        await RatingLabel.ScaleToAsync(1.3, 100);
        await RatingLabel.ScaleToAsync(1, 100);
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

        // if you picked your own cover I use it now, and the old picture can go
        string oldCover = "";
        if (_newCover != "") {
            oldCover = updatedBook.CustomCover;
            updatedBook.CustomCover = _newCover;
            _newCover = "";
        }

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

        // if the page went up I write it down in the reading history (my extra feature)
        int pagesRead = updatedBook.CurrentPage - Book.CurrentPage;
        if (pagesRead > 0)
            updatedBook.History.Add(new ReadingEntry { Date = DateTime.Now, Pages = pagesRead });

        await App.Library.ReplaceBook(Book, updatedBook);
        LibraryBook.DeleteCoverFile(oldCover);
        await Shell.Current.GoToAsync("..");
    }

    private async void Cancel_Clicked(object? sender, EventArgs e) {
        // you didnt save, so I delete the picture you picked
        LibraryBook.DeleteCoverFile(_newCover);
        _newCover = "";
        await Shell.Current.GoToAsync("..");
    }

    // here you can pick your own picture for the cover with the FilePicker (week 10)
    private async void ChangeCover_Clicked(object? sender, EventArgs e) {
        try {
            PickOptions options = new()
            {
                PickerTitle = "Please select a picture for the cover",
                FileTypes = FilePickerFileType.Images
            };
            FileResult? result = await FilePicker.Default.PickAsync(options);

            // you pressed cancel
            if (result == null)
                return;

            string name = result.FileName.ToLower();
            if (!name.EndsWith(".jpg") && !name.EndsWith(".jpeg") && !name.EndsWith(".png")) {
                await DisplayAlertAsync("Wrong file", "Please pick a .jpg or .png picture.", "OK");
                return;
            }

            // I copy the picture into the app folder, so it is still there when the app opens again
            string fileName = "cover_" + DateTime.Now.Ticks + Path.GetExtension(name);
            string path = LibraryBook.GetCoverPath(fileName);
            await CopyPickedFile(result, path);

            // if you already picked a picture on this page I dont need that one any more
            LibraryBook.DeleteCoverFile(_newCover);
            _newCover = fileName;

            CoverImage.Source = ImageSource.FromStream(() => File.OpenRead(path));
        }
        catch (Exception) {
            await DisplayAlertAsync("Error", "Could not load the picture.", "OK");
        }
    }

    // the files close when this method ends, so the picture is ready to use after it
    private async Task CopyPickedFile(FileResult result, string path) {
        using Stream input = await result.OpenReadAsync();
        using FileStream output = File.Create(path);
        await input.CopyToAsync(output);
    }

    // I ask first so you dont remove a book by accident
    private async void Remove_Clicked(object? sender, EventArgs e) {
        if (Book == null)
            return;

        bool answer = await DisplayAlertAsync("Remove book", $"Do you want to remove {Book.Title} from your library?", "Yes", "No");
        if (answer) {
            LibraryBook.DeleteCoverFile(_newCover);
            _newCover = "";
            await App.Library.RemoveBook(Book);
            await Shell.Current.GoToAsync("..");
        }
    }
}
