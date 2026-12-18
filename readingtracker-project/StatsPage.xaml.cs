using readingtracker_project.Models;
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
        ShowMonths();
        await AnimateChallengeCard();
    }

    // the challenge card slides up and fades in at the same time (Task.WhenAll from week 4)
    private async Task AnimateChallengeCard() {
        ChallengeCard.Opacity = 0;
        ChallengeCard.TranslationY = 40;
        await Task.WhenAll(
            ChallengeCard.FadeToAsync(1, 500),
            ChallengeCard.TranslateToAsync(0, 0, 500, Easing.SpringOut)
        );

        // if I reached my goal the card jumps a bit, like a small celebration
        if (_viewmodel.GoalReached) {
            await ChallengeCard.ScaleToAsync(1.05, 200);
            await ChallengeCard.ScaleToAsync(1, 200);
        }
    }

    // I make one row for every month in code, like adding the labels in the week 6 demo
    private void ShowMonths() {
        MonthsLayout.Clear();

        foreach (MonthStat month in _viewmodel.Months) {
            Grid row = new Grid { ColumnSpacing = 10 };
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(40)));
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
            row.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(30)));

            Label name = new Label { Text = month.Name, VerticalOptions = LayoutOptions.Center };
            ProgressBar bar = new ProgressBar { Progress = month.Progress, VerticalOptions = LayoutOptions.Center };
            Label count = new Label
            {
                Text = month.Count.ToString(),
                HorizontalTextAlignment = TextAlignment.End,
                VerticalOptions = LayoutOptions.Center
            };

            row.Add(name);
            row.Add(bar);
            row.Add(count);
            Grid.SetColumn(bar, 1);
            Grid.SetColumn(count, 2);

            MonthsLayout.Add(row);
        }
    }

    private async void Settings_Clicked(object? sender, EventArgs e) {
        await Shell.Current.GoToAsync(nameof(SettingsPage));
    }
}
