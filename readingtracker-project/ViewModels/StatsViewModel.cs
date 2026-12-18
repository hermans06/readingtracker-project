using System.ComponentModel;
using System.Runtime.CompilerServices;
using readingtracker_project.Models;

namespace readingtracker_project.ViewModels
{
    // this class works out all the numbers for the stats page
    public class StatsViewModel : INotifyPropertyChanged
    {
        private string _challengeTitle = "";
        private string _goalText = "";
        private double _goalProgress = 0;
        private string _goalMessage = "";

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
