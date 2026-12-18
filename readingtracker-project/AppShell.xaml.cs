namespace readingtracker_project
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // pages that are not tabs need a route so I can go to them
            Routing.RegisterRoute(nameof(BookDetailsPage), typeof(BookDetailsPage));
            Routing.RegisterRoute(nameof(LibraryBookPage), typeof(LibraryBookPage));
            Routing.RegisterRoute(nameof(SettingsPage), typeof(SettingsPage));
        }
    }
}
