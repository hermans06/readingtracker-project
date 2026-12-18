using readingtracker_project.ViewModels;

namespace readingtracker_project;

public partial class StatsPage : ContentPage
{
    private StatsViewModel _viewmodel;

    public StatsPage()
    {
        InitializeComponent();
        _viewmodel = new StatsViewModel();
        BindingContext = _viewmodel;
    }

    // I work out the stats every time the page shows, because the books or the goal could have changed
    protected override async void OnAppearing() {
        base.OnAppearing();
        await App.Library.LoadBooks();
        _viewmodel.Refresh(App.Library.GetAllBooks(), App.Settings.YearlyGoal, DateTime.Now);
    }

    private async void Settings_Clicked(object? sender, EventArgs e) {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
}
