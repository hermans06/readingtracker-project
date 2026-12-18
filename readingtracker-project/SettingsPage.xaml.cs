using readingtracker_project.Models;

namespace readingtracker_project;

public partial class SettingsPage : ContentPage
{
    // I change a copy of the settings, so Cancel and the back button dont change anything (week 9)
    private AppSettings _copy = App.Settings.Clone();

    public SettingsPage()
    {
        InitializeComponent();

        ThemePicker.ItemsSource = AppSettings.ThemeOptions;
        SortPicker.ItemsSource = AppSettings.SortOptions;
        CoverSizePicker.ItemsSource = AppSettings.CoverSizeOptions;

        // here I show the settings that are saved now
        ThemePicker.SelectedIndex = _copy.Theme;
        SortPicker.SelectedIndex = _copy.DefaultSort;
        CoverSizePicker.SelectedIndex = _copy.CoverSize;
        GoalStepper.Value = _copy.YearlyGoal;
        GoalLabel.Text = $"{_copy.YearlyGoal} books";
    }

    private void GoalStepper_ValueChanged(object? sender, ValueChangedEventArgs e) {
        GoalLabel.Text = $"{(int)e.NewValue} books";
    }

    // only Save changes the real settings
    private async void Save_Clicked(object? sender, EventArgs e) {
        if (ThemePicker.SelectedIndex >= 0)
            _copy.Theme = ThemePicker.SelectedIndex;
        if (SortPicker.SelectedIndex >= 0)
            _copy.DefaultSort = SortPicker.SelectedIndex;
        if (CoverSizePicker.SelectedIndex >= 0)
            _copy.CoverSize = CoverSizePicker.SelectedIndex;
        _copy.YearlyGoal = (int)GoalStepper.Value;

        App.Settings.CopyFrom(_copy);
        App.Settings.Save();

        // I use the new settings straight away, you dont have to restart the app
        if (Application.Current != null)
            App.ApplySettings(Application.Current);

        await Shell.Current.GoToAsync("..");
    }

    private async void Cancel_Clicked(object? sender, EventArgs e) {
        await Shell.Current.GoToAsync("..");
    }
}
