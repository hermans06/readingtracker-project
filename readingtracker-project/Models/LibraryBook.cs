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

        // same as in the search results, my own picture if there is no cover
        [JsonIgnore]
        public string CoverUrl
        {
            get
            {
                if (CoverId == null)
                    return "no_cover.png";

                return $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg";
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
                DateFinished = DateFinished
            };
        }
    }
}
