using System.Text.Json.Serialization;

namespace readingtracker_project.Models
{
    // this is a book that the user saved in their own library
    // it gets saved to a json file so I kept it simple with normal properties
    public class LibraryBook
    {
        // the 3 reading statuses from the project brief
        public const string WantToRead = "Want to Read";
        public const string CurrentlyReading = "Currently Reading";
        public const string Completed = "Completed";

        // I use this list for the Picker so the order is the same everywhere
        public static readonly string[] StatusOptions = { WantToRead, CurrentlyReading, Completed };

        // the key from open library, I use it to check if the book is already in the library
        public string Key { get; set; } = "";
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int? FirstPublishYear { get; set; }
        public int? CoverId { get; set; }

        public string Status { get; set; } = WantToRead;
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int Rating { get; set; }
        public string Review { get; set; } = "";

        public DateTime DateAdded { get; set; }
        // this stays empty until the book is finished
        public DateTime? DateFinished { get; set; }

        // the file name of my own cover picture in the app folder, empty if I didnt pick one
        public string CustomCover { get; set; } = "";

        // every time the page goes up I add an entry here (my extra feature)
        public List<ReadingEntry> History { get; set; } = new();

        // the last 5 times I read this book, newest first
        [JsonIgnore]
        public string HistoryText
        {
            get
            {
                if (History.Count == 0)
                    return "Nothing yet, it fills in when you update your page";

                List<string> lines = new List<string>();
                for (int i = History.Count - 1; i >= 0 && lines.Count < 5; i--) {
                    ReadingEntry entry = History[i];
                    if (entry.Pages == 1)
                        lines.Add($"{entry.Date:dd MMM}: read 1 page");
                    else
                        lines.Add($"{entry.Date:dd MMM}: read {entry.Pages} pages");
                }
                return string.Join("\n", lines);
            }
        }

        // my own picture goes first, then the open library cover, and my placeholder if there is none
        [JsonIgnore]
        public string CoverUrl
        {
            get
            {
                if (CustomCover != "") {
                    string path = GetCoverPath(CustomCover);
                    if (File.Exists(path))
                        return path;
                }

                if (CoverId == null)
                    return "no_cover.png";

                return $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg";
            }
        }

        // the full path of a cover picture in the app folder
        public static string GetCoverPath(string fileName) {
            return Path.Combine(FileSystem.Current.AppDataDirectory, fileName);
        }

        // here I delete a cover picture I dont need any more
        public static void DeleteCoverFile(string fileName) {
            if (fileName == "")
                return;

            try {
                string path = GetCoverPath(fileName);
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (Exception) {
                // if it doesnt get deleted it is just an extra file, nothing breaks
            }
        }

        [JsonIgnore]
        public string YearText
        {
            get
            {
                if (FirstPublishYear == null)
                    return "Year unknown";

                return $"First published {FirstPublishYear}";
            }
        }

        // how much of the book is read, from 0 to 1 because the ProgressBar wants it like that
        [JsonIgnore]
        public double ProgressValue
        {
            get
            {
                if (TotalPages <= 0) {
                    if (Status == Completed)
                        return 1;

                    return 0;
                }

                return Math.Min(1.0, (double)CurrentPage / TotalPages);
            }
        }

        [JsonIgnore]
        public string ProgressText
        {
            get
            {
                if (TotalPages <= 0) {
                    if (Status == Completed)
                        return "Finished";

                    return "No page count yet";
                }

                int percent = (int)(ProgressValue * 100);
                return $"Page {CurrentPage} of {TotalPages} ({percent}%)";
            }
        }

        [JsonIgnore]
        public string RatingText => GetRatingText(Rating);

        // here I make the stars for the rating, for example 3 is ★★★☆☆
        public static string GetRatingText(int rating) {
            if (rating <= 0)
                return "Not rated yet";

            string stars = "";
            for (int i = 1; i <= 5; i++) {
                if (i <= rating)
                    stars += "★";
                else
                    stars += "☆";
            }
            return stars;
        }

        // I make a copy of the book so the changes only count when you press Save (like the settings copy in week 9)
        public LibraryBook Clone() {
            return new LibraryBook
            {
                Key = Key,
                Title = Title,
                Author = Author,
                FirstPublishYear = FirstPublishYear,
                CoverId = CoverId,
                Status = Status,
                CurrentPage = CurrentPage,
                TotalPages = TotalPages,
                Rating = Rating,
                Review = Review,
                DateAdded = DateAdded,
                DateFinished = DateFinished,
                CustomCover = CustomCover,
                // a new list, so adding to the copy doesnt change the old book
                History = new List<ReadingEntry>(History)
            };
        }
    }
}
