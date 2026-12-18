using Microsoft.Extensions.DependencyInjection;
using readingtracker_project.Models;
using readingtracker_project.ViewModels;

namespace readingtracker_project
{
    public partial class App : Application
    {
        // I made one HttpClient here so the whole app uses the same one (like in lab 8)
        public static HttpClient Http { get; } = new HttpClient();

        // one library for the whole app so every page sees the same books (like App.Settings in week 9)
        public static LibraryViewModel Library { get; } = new LibraryViewModel();

        // the settings are shared the same way
        public static AppSettings Settings { get; } = new AppSettings();

        public App()
        {
            InitializeComponent();

            // open library wants to know the name of the app, so I added it here
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");

            // I load the saved settings when the app starts
            Settings.Load();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
