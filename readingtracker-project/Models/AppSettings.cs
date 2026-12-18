namespace readingtracker_project.Models
{
    // all my settings in one class (like AppSettings in week 9)
    // I save them with Preferences so they are still there after the app is closed (week 5)
    public class AppSettings
    {
        // I use these lists for the Pickers on the settings page
        public static readonly string[] ThemeOptions = { "Same as my device", "Light", "Dark" };
        public static readonly string[] SortOptions = { "Newest", "Title", "Author", "Rating" };
        public static readonly string[] CoverSizeOptions = { "Small", "Medium", "Large" };

        public int Theme { get; set; } = 0;
        public int DefaultSort { get; set; } = 0;
        public int YearlyGoal { get; set; } = 12;
        public int CoverSize { get; set; } = 1;

        // the name of the sort, the library needs the text and not the number
        public string DefaultSortName => SortOptions[DefaultSort];

        public void Load() {
            Theme = Preferences.Default.Get("Theme", 0);
            DefaultSort = Preferences.Default.Get("DefaultSort", 0);
            YearlyGoal = Preferences.Default.Get("YearlyGoal", 12);
            CoverSize = Preferences.Default.Get("CoverSize", 1);

            // if something weird got saved I go back to the normal value
            if (Theme < 0 || Theme >= ThemeOptions.Length)
                Theme = 0;
            if (DefaultSort < 0 || DefaultSort >= SortOptions.Length)
                DefaultSort = 0;
            if (YearlyGoal < 1 || YearlyGoal > 500)
                YearlyGoal = 12;
            if (CoverSize < 0 || CoverSize >= CoverSizeOptions.Length)
                CoverSize = 1;
        }

        public void Save() {
            Preferences.Default.Set("Theme", Theme);
            Preferences.Default.Set("DefaultSort", DefaultSort);
            Preferences.Default.Set("YearlyGoal", YearlyGoal);
            Preferences.Default.Set("CoverSize", CoverSize);
        }

        // the settings page changes a copy, so Cancel doesnt change anything (week 9)
        public AppSettings Clone() {
            return new AppSettings
            {
                Theme = Theme,
                DefaultSort = DefaultSort,
                YearlyGoal = YearlyGoal,
                CoverSize = CoverSize
            };
        }

        public void CopyFrom(AppSettings other) {
            Theme = other.Theme;
            DefaultSort = other.DefaultSort;
            YearlyGoal = other.YearlyGoal;
            CoverSize = other.CoverSize;
        }
    }
}
