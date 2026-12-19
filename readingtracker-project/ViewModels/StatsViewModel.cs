using System.ComponentModel;
using System.Runtime.CompilerServices;
using readingtracker_project.Models;

namespace readingtracker_project.ViewModels
{
    // this class works out all the numbers for the stats page
    public class StatsViewModel : INotifyPropertyChanged
    {
        private static readonly string[] MonthNames = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

        private string _challengeTitle = "";
        private string _goalText = "";
        private double _goalProgress = 0;
        private string _goalMessage = "";
        private string _statusText = "";
        private string _pagesText = "";
        private string _averageRatingText = "";
        private string _topAuthorsText = "";
        private string _streakText = "";
        private string _weekPagesText = "";

        public string StreakText
        {
            get => _streakText;
            set
            {
                if (_streakText != value) {
                    _streakText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string WeekPagesText
        {
            get => _weekPagesText;
            set
            {
                if (_weekPagesText != value) {
                    _weekPagesText = value;
                    OnPropertyChanged();
                }
            }
        }

        // the page makes the month bars from this list
        public List<MonthStat> Months { get; private set; } = new();

        public string StatusText
        {
            get => _statusText;
            set
            {
                if (_statusText != value) {
                    _statusText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string PagesText
        {
            get => _pagesText;
            set
            {
                if (_pagesText != value) {
                    _pagesText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string AverageRatingText
        {
            get => _averageRatingText;
            set
            {
                if (_averageRatingText != value) {
                    _averageRatingText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string TopAuthorsText
        {
            get => _topAuthorsText;
            set
            {
                if (_topAuthorsText != value) {
                    _topAuthorsText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ChallengeTitle
        {
            get => _challengeTitle;
            set
            {
                if (_challengeTitle != value) {
                    _challengeTitle = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GoalText
        {
            get => _goalText;
            set
            {
                if (_goalText != value) {
                    _goalText = value;
                    OnPropertyChanged();
                }
            }
        }

        public double GoalProgress
        {
            get => _goalProgress;
            set
            {
                if (_goalProgress != value) {
                    _goalProgress = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GoalMessage
        {
            get => _goalMessage;
            set
            {
                if (_goalMessage != value) {
                    _goalMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool GoalReached { get; private set; } = false;

        // here I count everything again, the page calls this every time it shows
        public void Refresh(List<LibraryBook> books, int goal, DateTime today) {
            if (goal < 1)
                goal = 1;

            // only the books I finished this year count for the challenge
            int finished = 0;
            foreach (LibraryBook book in books) {
                if (book.Status == LibraryBook.Completed && book.DateFinished != null && book.DateFinished.Value.Year == today.Year)
                    finished++;
            }

            GoalReached = finished >= goal;
            ChallengeTitle = $"My {today.Year} reading challenge";
            GoalText = $"{finished} of {goal} books finished";
            GoalProgress = Math.Min(1.0, (double)finished / goal);
            GoalMessage = MakeGoalMessage(finished, goal, today);

            CountMonths(books, today.Year);
            CountStatuses(books);
            AverageRatingText = MakeAverageRating(books);
            TopAuthorsText = MakeTopAuthors(books);
            CountReadingHabit(books, today);
        }

        // my extra feature: how many days in a row I read and how many pages in the last week
        private void CountReadingHabit(List<LibraryBook> books, DateTime today) {
            // a HashSet keeps every day only once (week 6)
            HashSet<DateTime> days = new HashSet<DateTime>();
            int weekPages = 0;
            DateTime weekStart = today.Date.AddDays(-6);

            foreach (LibraryBook book in books) {
                foreach (ReadingEntry entry in book.History) {
                    days.Add(entry.Date.Date);
                    if (entry.Date.Date >= weekStart)
                        weekPages += entry.Pages;
                }
            }

            // the streak still counts if I read yesterday but not yet today
            DateTime day = today.Date;
            if (!days.Contains(day))
                day = day.AddDays(-1);

            int streak = 0;
            while (days.Contains(day)) {
                streak++;
                day = day.AddDays(-1);
            }

            StreakText = streak == 1 ? "1 day in a row" : $"{streak} days in a row";
            WeekPagesText = $"{weekPages} pages in the last 7 days";
        }

        // here I count how many books I finished in every month of this year
        private void CountMonths(List<LibraryBook> books, int year) {
            int[] counts = new int[12];
            foreach (LibraryBook book in books) {
                if (book.Status == LibraryBook.Completed && book.DateFinished != null && book.DateFinished.Value.Year == year)
                    counts[book.DateFinished.Value.Month - 1]++;
            }

            // the month with the most books gets a full bar
            int most = 1;
            foreach (int count in counts) {
                if (count > most)
                    most = count;
            }

            List<MonthStat> months = new List<MonthStat>();
            for (int i = 0; i < 12; i++) {
                months.Add(new MonthStat
                {
                    Name = MonthNames[i],
                    Count = counts[i],
                    Progress = (double)counts[i] / most
                });
            }
            Months = months;
        }

        // how many books have each status and how many pages I read in total
        private void CountStatuses(List<LibraryBook> books) {
            int wantToRead = 0;
            int reading = 0;
            int completed = 0;
            int pages = 0;
            foreach (LibraryBook book in books) {
                if (book.Status == LibraryBook.WantToRead)
                    wantToRead++;
                else if (book.Status == LibraryBook.CurrentlyReading)
                    reading++;
                else if (book.Status == LibraryBook.Completed)
                    completed++;
                pages += book.CurrentPage;
            }

            StatusText = $"Want to Read: {wantToRead}\nCurrently Reading: {reading}\nCompleted: {completed}";
            PagesText = $"{pages} pages read";
        }

        // the average of the ratings I gave to finished books (0 means not rated so I skip those)
        private string MakeAverageRating(List<LibraryBook> books) {
            int total = 0;
            int rated = 0;
            foreach (LibraryBook book in books) {
                if (book.Status == LibraryBook.Completed && book.Rating > 0) {
                    total += book.Rating;
                    rated++;
                }
            }

            if (rated == 0)
                return "Rate the books you finished to see this";

            double average = (double)total / rated;
            string stars = LibraryBook.GetRatingText((int)Math.Round(average));
            return $"{stars}  {average:0.0} out of 5 from {rated} books";
        }

        // here I find the authors I finished the most books from
        private string MakeTopAuthors(List<LibraryBook> books) {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            foreach (LibraryBook book in books) {
                if (book.Status == LibraryBook.Completed) {
                    // some books have more than one author, so every author gets counted (Split like in lab 8)
                    string[] authors = book.Author.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                    foreach (string author in authors) {
                        if (author != "Unknown author") {
                            if (counts.ContainsKey(author))
                                counts[author]++;
                            else
                                counts[author] = 1;
                        }
                    }
                }
            }

            // I pick the top 3 one by one
            List<string> top = new List<string>();
            List<string> lines = new List<string>();
            for (int i = 0; i < 3; i++) {
                string best = "";
                int bestCount = 0;
                foreach (string author in counts.Keys) {
                    if (!top.Contains(author) && counts[author] > bestCount) {
                        best = author;
                        bestCount = counts[author];
                    }
                }
                if (best == "")
                    break;

                top.Add(best);
                lines.Add(bestCount == 1 ? $"{i + 1}. {best} (1 book)" : $"{i + 1}. {best} ({bestCount} books)");
            }

            if (lines.Count == 0)
                return "Finish some books to see your top authors";

            return string.Join("\n", lines);
        }

        // here I check if I am on track for my goal
        private string MakeGoalMessage(int finished, int goal, DateTime today) {
            if (finished >= goal)
                return "You reached your goal, well done!";

            // how many books I should have by now if I read at the same speed all year
            int daysInYear = DateTime.IsLeapYear(today.Year) ? 366 : 365;
            int shouldHave = (int)((double)goal * today.DayOfYear / daysInYear);
            int behind = shouldHave - finished;

            if (behind <= 0)
                return $"You are on track, {goal - finished} more to go";
            if (behind == 1)
                return "You are 1 book behind, keep going!";

            return $"You are {behind} books behind, keep going!";
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        // this tells the page that something changed (I took it from the lecture notes)
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
